using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace OopAssignment.CLI;

public class ParsedCommand
{
    public string Name { get; set; } = "";
    public List<string> Arguments { get; } = new();
    public Dictionary<string, string> Options { get; } = new();
}

public class CommandParser
{
    public ParsedCommand Parse(string input)
    {
        var result = new ParsedCommand();

        var matches = Regex.Matches(input, "\"[^\"]*\"|[^\\s\"]+");
        var tokens = new List<string>();

        foreach (Match match in matches)
        {
            tokens.Add(match.Value.Trim('"'));
        }

        if (tokens.Count == 0)
            return result;

        result.Name = tokens[0].ToLowerInvariant();

        for (int i = 1; i < tokens.Count; i++)
        {
            string token = tokens[i];

            if (token.StartsWith("--"))
            {
                string key = token.Substring(2);
                string value = "true";

                if (i + 1 < tokens.Count &&
                    !tokens[i + 1].StartsWith("--"))
                {
                    value = tokens[++i];
                }

                result.Options[key] = value;
            }
            else
            {
                result.Arguments.Add(token);
            }
        }

        return result;
    }
}