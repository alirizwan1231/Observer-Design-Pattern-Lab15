using ObserverDesignPatternLab15;

Console.WriteLine("===== Observer Design Pattern =====");

YouTubeChannel channel = new YouTubeChannel("Code With Ali");

Subscriber ahmed = new Subscriber("Ahmed");
Subscriber fatima = new Subscriber("Fatima");
Subscriber bilal = new Subscriber("Bilal");

channel.Subscribe(ahmed);
channel.Subscribe(fatima);
channel.Subscribe(bilal);

// All three subscribers are notified automatically.
channel.UploadVideo("C# Design Patterns Explained");

Console.WriteLine();
Console.WriteLine("Bilal unsubscribes from the channel.");
channel.Unsubscribe(bilal);
Console.WriteLine();

// Now only Ahmed and Fatima are notified.
channel.UploadVideo("ASP.NET Core Full Course");
