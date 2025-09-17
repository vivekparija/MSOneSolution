namespace Shared.Messages;
public interface IPersonMessage
{
    public int Id { get; set; }
    public string Name { get; set; }
}
public class PersonMessage : IPersonMessage
{
    public int Id { get; set; }
    public string Name { get; set; }
}