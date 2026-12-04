
using System;
using System.Collections.Generic;
using System.Linq;
using OopAssignment.TextSystem;
using Lab2.Infra;
using OopAssignment.TextSystem.DTO;
using Lab2.Data;
using OopAssignment.TextSystem.Models;

namespace OopAssignment.CLI;

public class TextCommands : ICommandStrategy
{
    private Repository<DocumentModel> _repository = new();

private readonly JsonStorage<DocumentModel> _storage = new();

private const string SaveFile = "documents.json";
    private readonly IDisplayer _displayer;
    private void Display(string message)
{
    _displayer.Display(
        new Lab2.Infra.DTO.MessageDto(message));
}
    private readonly TextFactory _factory = new();
    private Text _document;
    private readonly List<Container> _path = new();

    private Container Current => _path[_path.Count - 1];

    public TextCommands(IDisplayer? displayer = null)
{
    _displayer = displayer ?? new ConsoleDisplayer();
    _document = _factory.CreateText();
    _path.Add(_document);
}

    public void Register(CommandRegistry registry)
    {
        registry.Register("pwd", Pwd);
        registry.Register("print", Print);
        registry.Register("up", Up);
        registry.Register("add", Add);
        registry.Register("cd", Cd);
        registry.Register("rm", Rm);
        registry.Register("save", Save);
        registry.Register("load", Load);
    }

    private void Pwd(ParsedCommand command)
    {
        var names = _path.OfType<Heading>()
            .Select(heading => heading.Title);

        Display("/" + string.Join("/", names));
    }

    private void Print(ParsedCommand command)
{
    if (command.Options.ContainsKey("whole"))
        _displayer.Display(new DocumentDto(_document));
    else
        _displayer.Display(
            new Lab2.Infra.DTO.MessageDto(Current.Render()));
}

    private void Up(ParsedCommand command)
    {
        if (_path.Count > 1)
            _path.RemoveAt(_path.Count - 1);
        else
            Display("Already at root.");
    }

    private void Add(ParsedCommand command)
    {
        if (command.Arguments.Count < 2)
        {
            Display("Usage: add container|leaf type");
            return;
        }

        string category = command.Arguments[0].ToLowerInvariant();
        string type = command.Arguments[1].ToLowerInvariant();

        if (category == "container" && type == "heading")
        {
            Console.Write("Heading title: ");
            string title = Console.ReadLine() ?? "";

            Console.Write("Heading level (1-6): ");

            if (!int.TryParse(Console.ReadLine(), out int level)
                || level < 1 || level > 6)
            {
                Display("Invalid heading level.");
                return;
            }

        var heading = _factory.CreateHeading(title, level);
if (command.Options.TryGetValue("id", out var id))
    heading.Id = id;
Current.Add(heading);
        }
        else if (category == "leaf" && type == "paragraph")
        {
            Console.Write("Paragraph content: ");
            string content = Console.ReadLine() ?? "";

            var paragraph = _factory.CreateParagraph(content);
if (command.Options.TryGetValue("id", out var id))
    paragraph.Id = id;
Current.Add(paragraph);
        }
        else if (category == "leaf" && type == "link")
        {
            Console.Write("Link label: ");
            string label = Console.ReadLine() ?? "";

            Console.Write("URL: ");
            string url = Console.ReadLine() ?? "";

            var link = _factory.CreateLink(label, url);
if (command.Options.TryGetValue("id", out var id))
    link.Id = id;
Current.Add(link);
        }
        else if (category == "leaf" && type == "image")
        {
            Console.Write("Image description: ");
            string description = Console.ReadLine() ?? "";

            Console.Write("Image path: ");
            string path = Console.ReadLine() ?? "";

            var image = _factory.CreateImage(description, path);
if (command.Options.TryGetValue("id", out var id))
    image.Id = id;
Current.Add(image);
        }
        else
        {
            Display("Unknown element type.");
            return;
        }

        Display("Element added.");
    }

    private void Cd(ParsedCommand command)
    {
        if (command.Arguments.Count == 0)
        {
            Display("Usage: cd path");
            return;
        }

        string path = command.Arguments[0];

        var newPath = path.StartsWith("/")
            ? new List<Container> { _document }
            : new List<Container>(_path);

        var parts = path.Split('/',
            StringSplitOptions.RemoveEmptyEntries);

        foreach (string part in parts)
        {
            if (part == ".")
                continue;

            if (part == "..")
            {
                if (newPath.Count > 1)
                    newPath.RemoveAt(newPath.Count - 1);

                continue;
            }

            var heading = newPath[newPath.Count - 1]
    .Children.OfType<Heading>()
    .FirstOrDefault(h =>
        string.Equals(h.Title, part,
            StringComparison.OrdinalIgnoreCase) ||
        string.Equals(h.Id, part,
            StringComparison.OrdinalIgnoreCase));

            if (heading == null)
            {
                Display("Path not found.");
                return;
            }

            newPath.Add(heading);
        }

        _path.Clear();
        _path.AddRange(newPath);

        Pwd(command);
    }

    private void Rm(ParsedCommand command)
    {
        Container parent;
        IText element;

        if (command.Arguments.Count == 0)
        {
            if (_path.Count == 1)
            {
                Display("Cannot remove root.");
                return;
            }

            element = Current;
            parent = _path[_path.Count - 2];
        }
        else
        {
            parent = Current;
            string name = command.Arguments[0];

            var found = parent.Children.FirstOrDefault(e =>
    string.Equals(
        e is Heading h ? h.Title : e.Render(),
        name,
        StringComparison.OrdinalIgnoreCase) ||
    string.Equals(e.Id, name,
        StringComparison.OrdinalIgnoreCase));

            if (found == null)
            {
                Display("Element not found.");
                return;
            }

            element = found;
        }

        Console.Write("Remove element? (y/n): ");

        if (!string.Equals(Console.ReadLine(), "y",
            StringComparison.OrdinalIgnoreCase))
        {
            Display("Cancelled.");
            return;
        }

        int index = parent.Children.ToList().IndexOf(element);

        if (index >= 0)
        {
            parent.RemoveAt(index);

            if (command.Arguments.Count == 0)
                _path.RemoveAt(_path.Count - 1);

            Display("Element removed.");
        }
    }
private void Save(ParsedCommand command)
{
    try
    {
        _repository = _storage.Load(SaveFile);

        var model = DocumentMapper.ToModel(_document);

        _repository.Add("document", model);

        _storage.Save(SaveFile, _repository);

        Display("Document saved successfully.");
    }
    catch (Exception ex)
    {
        Display("Save error: " + ex.Message);
    }
}

private void Load(ParsedCommand command)
{
    try
    {
        _repository = _storage.Load(SaveFile);

        var model = _repository.Get("document");

        if (model == null)
        {
            Display("Saved document not found.");
            return;
        }

        _document = DocumentMapper.FromModel(model);

        _path.Clear();
        _path.Add(_document);

        Display("Document loaded successfully.");
    }
    catch (Exception ex)
    {
        Display("Load error: " + ex.Message);
    }
}
}
