# Lab 15 — Observer Design Pattern in C#

Software Modeling Technologies (LAB) — Ali Rizwan (25-ST-020)

A YouTube channel example of the Observer pattern:

- `YouTubeChannel` is the subject. It keeps a list of subscribers.
- `ISubscriber` is the observer interface with an `Update()` method.
- `Subscriber` is the concrete observer.
- When a video is uploaded, every subscriber is notified automatically.
  Unsubscribing removes the observer from the list.

## How to run
```
dotnet run
```
