# Saraff.Twain.Extensions
Saraff.Twain.NET Extensions (LINQ to TWAIN).

![license: LGPL 3.0 or later](https://img.shields.io/badge/license-LGPL%203.0%20or%20later-blue?style=flat&logo=git) ![NuGet version](https://img.shields.io/nuget/v/Saraff.Twain.Extensions.svg?style=flat&logo=nuget) ![NuGet downloads](https://img.shields.io/nuget/dt/Saraff.Twain.Extensions.svg?style=flat&logo=nuget)

To install Saraff.Twain.NET, run the following command in the [Package Manager Console](https://docs.nuget.org/docs/start-here/using-the-package-manager-console)
```
PM> Install-Package Saraff.Twain.Extensions
```
Also, you can see: 
* [NuGet package of the Saraff.Twain.Extensions](https://www.nuget.org/packages/Saraff.Twain.Extensions/)
* [Wiki of the Saraff.Twain.Extensions](https://saraff-9eb1047a4beb4cef8506b29ba325bd5a.github.io/sarafftwainext/)

## Requirements

* .NET Framework 4.6.2 or .NET 8 (Windows)
* [Saraff.Twain.NET](https://www.nuget.org/packages/Saraff.Twain) 1.0.35 or later

## Building

```
dotnet restore Saraff.Twain.Extensions.sln
dotnet build Saraff.Twain.Extensions.sln -c Release
dotnet test Saraff.Twain.Extensions.sln -c Release
dotnet pack Saraff.Twain.Extensions.csproj -c Release -o artifacts
```

## Migration notes

* The TWAIN Data Source is no longer opened implicitly when reading `XDs.Twain32`.
  Use `XDs.Open()` (or a transfer method) to open it explicitly and `XDs.Close()` to close it.
* `XDsm.Dispose()` now unsubscribes event handlers and is safe to call more than once.
* The default language/country of `XDsm.Create()` is now `ENGLISH_USA`/`USA`.
  Pass explicit values to keep the previous `RUSSIAN`/`BELARUS` behavior.
* `XCapability<T>.Id` is obsolete; use `XCapability<T>.CapabilityId` instead.

## Publishing

The package is published with [NuGet Trusted Publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing)
(OIDC, no long-lived API key). Publishing is performed by `.github/workflows/publish.yml`.

1. Create a Trusted Publishing policy at <https://www.nuget.org/account/trustedpublishing>
   with these values (case-insensitive):

   | Field | Value |
   | --- | --- |
   | Repository Owner | `saraff-9EB1047A4BEB4cef8506B29BA325BD5A` |
   | Repository | `Saraff.Twain.Extensions` |
   | Workflow File | `publish.yml` |
   | Environment | `nuget` |

   Choose the account/organization that owns `Saraff.Twain.Extensions` as the policy owner,
   and scope the policy to the `Saraff.Twain.Extensions` package.

2. In GitHub, create an environment named `nuget`
   (`Settings → Environments → New environment`) and add a secret named `NUGET_USER`
   with your **nuget.org profile name** (not the email address). Optionally add required
   reviewers to that environment to gate releases.

3. Bump `<Version>` in `Saraff.Twain.Extensions.csproj`, then push a matching tag:

   ```
   git tag v1.0.3
   git push origin v1.0.3
   ```

The workflow builds and tests the solution, packs the package, exchanges the GitHub OIDC
token for a short-lived NuGet API key, and pushes the package to nuget.org.
