<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: install-scowl

Verdict: send back

By a separate agent, which did not write the recipe, 2026-12-28, with ScOWL 0.4.0-preview.1 from nuget.org, on Windows. All cases pass, and lint has no findings. The main commands were also run by hand with the .NET SDKs 10.0.405 and 11.0.101, and `run.ps1` in PowerShell 7, each time with a home folder of its own. The links of the cited sources open, and no paragraph has more than 60 words.

1. Medium, items 5 and 13: "Every ScOWL so far is a preview" is false. ScOWL's releases page has 0.1.0 and 0.2.0, which are not previews. It matters for the downloads: the README that the recipe cites sends the reader to the latest release, and that is 0.2.0, which is older and cannot calculate. To satisfy:
   - "Every ScOWL on NuGet so far is a preview." Change the claim of `without-a-version` in the same way: "because every version on NuGet so far is a preview".
   - After "downloads with .NET inside": "Take 0.4.0-preview.1 from the list of releases. The one that GitHub calls the latest is 0.2.0, and is older."
2. Medium, items 4 and 5: the advice about `PATH` has no case, and on Windows it leads to a command that can do harm. The message names the folder, and tells the reader to run `setx PATH "%PATH%;..."`. `setx` cuts a value at 1,024 characters, and PowerShell does not fill in `%PATH%`. That is from general knowledge: it was not tried, because it would change the computer. To satisfy: "If it still does not, add the folder `.dotnet/tools` in your home folder to your `PATH`. On Windows, do that in the system{apos}s settings, and not with the `setx` command that the message shows, which can cut a long `PATH` short."
3. Minor, item 5: a reader with only .NET 11 thinks that this is not for them. The package says that it runs on a later major version, and it ran on a copy of the .NET 11.0.1 runtime with no .NET 10 beside it. To satisfy: "With the .NET 10 software development kit (SDK), or a later one, on your computer". Say in the Discussion that 11 was tried by hand.
4. Minor, item 6: the paragraph on `dotnet tool update` and `dotnet tool uninstall` leaves out `--global`. Without it, both end with exit code 1 and "Cannot find a manifest file". To satisfy: "`dotnet tool update --global` with `--prerelease` brings a newer version later, and `dotnet tool uninstall --global` takes it away."
5. Minor, item 1: after this recipe the reader still cannot run many of the others, because they make their database with `sqlite3`. To satisfy, add: "Many recipes also use `sqlite3`, to make a small database; see <<sqlite-cli>>." Put `sqlite-cli` in `references:`.
6. Minor, item 12: the case `without-a-version` checks only that the message has the package's name, so another error with that name would pass. To satisfy: `stderr-matches: 'scowly\.scowl is not found'`. That is what both SDKs print.

Not tried: Linux, macOS, the downloads, a real change of `PATH`, a first install on a computer without `.dotnet/tools`, and an update from one version to a newer one, because NuGet has only one.
