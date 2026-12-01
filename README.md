# Saraff.TwainX.NET Extensions
Saraff.TwainX.NET Extensions (LINQ to TWAIN).

![license: LGPL 3.0 or later](https://img.shields.io/badge/license-LGPL%203.0%20or%20later-blue?style=flat&logo=git) ![NuGet version](https://img.shields.io/nuget/v/Saraff.TwainX.Extensions.svg?style=flat&logo=nuget) ![NuGet downloads](https://img.shields.io/nuget/dt/Saraff.TwainX.Extensions.svg?style=flat&logo=nuget)

To install Saraff.TwainX.Extensions, run the following command in the [Package Manager Console](https://docs.nuget.org/docs/start-here/using-the-package-manager-console)
```
PM> Install-Package Saraff.TwainX.Extensions
```

The package depends on [Saraff.TwainX](https://www.nuget.org/packages/Saraff.TwainX/) 1.0.35.

Also, you can see:
* [NuGet package of the Saraff.TwainX.Extensions](https://www.nuget.org/packages/Saraff.TwainX.Extensions/)
* [Wiki of the Saraff.TwainX.Extensions](https://saraff-9eb1047a4beb4cef8506b29ba325bd5a.github.io/sarafftwainext/)

## Event based acquisition

```csharp
using (var dsm = XDsm.Create()) {
    var ds = dsm.DataSources.First();

    ds.NativeTransfer(
        result => { /* result.Stream contains the image */ },
        completeCallback: () => { /* acquisition completed */ },
        errorCallback: error => { /* handle error */ });
}
```

Capabilities are accessed through `XDs.GetCapability<T>`:

```csharp
var pixelType = ds.GetCapability<TwPixelType>(TwCap.IPixelType);
pixelType.Set(TwPixelType.RGB);
```

## Asynchronous acquisition

`XDs.AcquireAsync` uses the asynchronous acquisition API of Saraff.TwainX 1.0.35. It runs on a dedicated STA thread,
returns all transferred pages as streams, supports cancellation and progress reporting, and uses buffered memory
transfer internally.

```csharp
var options = new TwainXAcquireOptions {
    ShowUI = false,
    MaxImages = 1,
    Progress = new Progress<TwainXAcquisitionProgress>(p => {
        Console.WriteLine($"Page {p.PageNumber}: {p.ImageInfo.ImageWidth}x{p.ImageInfo.ImageLength}");
    })
};

using (var dsm = XDsm.Create()) {
    var ds = dsm.DataSources.First();
    using (var result = await ds.AcquireAsync(options, session => {
        session.GetCapability<TwPixelType>(TwCap.IPixelType).Set(TwPixelType.RGB);
    }, cancellationToken)) {
        foreach (var stream in result.Streams) {
            // use the image stream
        }
    }
}
```

Notes:
* The caller owns `TwainXAcquisitionResult` and its streams and must dispose them.
* The configure callback is invoked on the acquisition thread. Capabilities created inside it are valid only during that callback.
* The asynchronous session creates its own `TwainX` instance. Do not run it concurrently with the event based transfer methods of the same `XDsm`.
* Only buffered memory transfer is used by the asynchronous API.
