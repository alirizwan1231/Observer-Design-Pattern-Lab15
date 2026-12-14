namespace ObserverDesignPatternLab15;

// Concrete observer: a person who subscribes to the channel.
public class Subscriber : ISubscriber
{
    public string Name { get; }

    public Subscriber(string name)
    {
        Name = name;
    }

    public void Update(string channelName, string videoTitle)
    {
        Console.WriteLine($"  -> {Name} got a notification: {channelName} uploaded \"{videoTitle}\"");
    }
}
