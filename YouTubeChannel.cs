namespace ObserverDesignPatternLab15;

// Subject: the YouTube channel keeps a list of subscribers (observers).
// When a new video is uploaded, it notifies every subscriber.
public class YouTubeChannel
{
    private readonly List<ISubscriber> _subscribers = new();

    public string Name { get; }

    public YouTubeChannel(string name)
    {
        Name = name;
    }

    public void Subscribe(ISubscriber subscriber)
    {
        _subscribers.Add(subscriber);
    }

    public void Unsubscribe(ISubscriber subscriber)
    {
        _subscribers.Remove(subscriber);
    }

    public void UploadVideo(string videoTitle)
    {
        Console.WriteLine($"[{Name}] New video uploaded: \"{videoTitle}\"");
        NotifySubscribers(videoTitle);
    }

    private void NotifySubscribers(string videoTitle)
    {
        foreach (ISubscriber subscriber in _subscribers)
        {
            subscriber.Update(Name, videoTitle);
        }
    }
}
