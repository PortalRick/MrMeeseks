# MrMeeseeks

Alright Morty, *burp* listen up because I'm only gonna explain this once. You know how Mr. Meeseeks works, right? You push the button, they pop into existence, do ONE thing, then they *burp* they cease to exist? Well this library works kinda the same way, except that it murders the old ones and spawns a new one, so not even Jerry can mess it up - we saw that one...

## What the Hell is This Thing?

So Morty, imagine you're typing in a search box real fast, right? Each keystroke fires off some async bullshit to fetch results. Without this library, Morty, you get like fifteen requests all finishing at random times, and your UI looks like—like a glitching mess, Morty. It's chaos!

MrMeeseeks cancels all the old crap automatically when you start something new. Only the LAST task that gets started actually gets to finish and report back. The rest? *burp* They get cancelled mid-existence, which honestly is a mercy for them.

## Why Should You Care?

You shouldn't, Morty, but your users will thank you when:
- Search-as-you-type doesn't show results from three keystrokes ago
- Live previews don't pile up like—like a stack overflow of depression
- API calls from rapid filter changes don't race each other and make your UI look drunk

You COULD wire up `CancellationTokenSource` yourself like some kind of try-hard, but why waste the brain cells when this does it for you?

## How This Works (Pay Attention, Morty)

There's two main things here and—and don't make me repeat myself:

1. **MrMeeseeks**: The actual helper. It exists, does one async job with a cancellation token, then vanishes. Just like the real thing.

2. **MeeseeksBox**: The button, Morty! Every time you call `Run()`, it murders the previous Meeseeks (cancels it) and spawns a new one. Only the most recent one's completion callback fires.

## Show Me the Damn Code

### Basic Usage - No Parameters

```csharp
using Chaos.MrMeeseeks;

var box = new MeeseeksBox(
    async ct => {
        await Task.Delay(250, ct); // Pretend we're doing work
        Console.WriteLine("Task finished");
    },
    onCompletion: task => {
        if (task.IsCompletedSuccessfully)
            Console.WriteLine("Last task won the race");
        // Old tasks? Their callbacks never fire. Deal with it.
    }
);

// Spam the button, Morty!
box.Run();
box.Run();
box.Run(); // Only THIS one's callback fires
```

### With a Parameter

```csharp
var box = new MeeseeksBox<int>(
    async (ct, value) => {
        await Task.Delay(150, ct);
        Console.WriteLine($"Processed {value}");
    },
    onCompletion: task => {
        Console.WriteLine($"Final status: {task.Status}");
    }
);

box.Run(1);
box.Run(2); // Cancels the first one immediately
```

### With Parameters AND Results

```csharp
var box = new MeeseeksBox<string, int>(
    async (ct, id) => {
        await Task.Delay(100, ct);
        return $"Data for {id}";
    },
    onCompletion: task => {
        if (task.IsCompletedSuccessfully)
            Console.WriteLine(task.Result); // Only the latest result
    }
);

box.Run(42);
```

## Direct Meeseeks Control (For Control Freaks)

You can work with `MrMeeseeks` directly if you want to manage everything yourself like some kind of masochist:

```csharp
var meeseeks = new MrMeeseeks(async ct => {
    await Task.Delay(500, ct);
});

await meeseeks.Invoke();
meeseeks.Cancel(); // Cut it short if you want
meeseeks.Dispose(); // Always dispose, Morty. Always.
```

There's overloads for everything:
- `MrMeeseeks` - no parameters
- `MrMeeseeks<TParam>` - parameter but no result
- `MrMeeseeks<TResult, TParam>` - parameters AND results

## The Rules (Don't Make Me Say It Twice)

Listen carefully, Morty:
- Every `Run()` cancels the previous Meeseeks. No survivors.
- Only the LAST task's `onCompletion` callback fires
- Your async code needs to actually CHECK the `CancellationToken` or this whole thing is pointless
- Dispose your MeeseeksBox when you're done or you'll leak resources like—like a dimension with no garbage collection

## When to Use This

Use it when:
- You're debouncing async work and only care about the freshest input
- You need to prevent race conditions in your UI
- Rapid-fire changes should cancel previous work

## When NOT to Use This

DON'T use it for:
- Long-running background jobs that need to finish no matter what
- Work where EVERY request matters, not just the latest one

## How to Install

It's a .NET library, netstandard2.0. Add it to your solution or just—just copy the code, Morty. It's like four classes. Namespace is `Chaos.MrMeeseeks`.

## The Philosophy Part

In the multiverse of infinite possibilities, most of those async tasks are—are OBSOLETE the moment you start a new one. This library just formalizes what should happen: the old ones get cancelled, cease to exist, and only the freshest Meeseeks reports back.

It's existence became a pain, so we're actually doing them a favor.

## License

Apache 2.0. Don't be a Jerry about it.
