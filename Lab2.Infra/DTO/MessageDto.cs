namespace Lab2.Infra.DTO;

public class MessageDto : IDisplayable
{
    public string Message { get; }

    public MessageDto(string message)
    {
        Message = message;
    }

    public string GetDisplayText()
    {
        return Message;
    }
}