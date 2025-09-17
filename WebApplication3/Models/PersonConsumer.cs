using MassTransit;
namespace Shared.Messages;
public class PersonConsumer : IConsumer<IPersonMessage>
{
    public Task Consume(ConsumeContext<IPersonMessage> context)
    {
        // Test success
        // Console.WriteLine("Triggered");
        // var message = context.Message;
        // Console.WriteLine($" [x] Received '{message.Name}' with Id: {message.Id}");
        
        //Test requesue
        throw new NotImplementedException();
        //return Task.CompletedTask;
    }
}

public interface IPersonMessage
{
    public int Id { get; set; }
    public string Name { get; set; }
}