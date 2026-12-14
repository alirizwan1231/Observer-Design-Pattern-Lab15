namespace ObserverDesignPatternLab15;

// Observer interface: every subscriber must have an Update method.
// The channel calls this method whenever something new happens.
public interface ISubscriber
{
    void Update(string channelName, string videoTitle);
}
