// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Writes a first ontology file for a database, and checks it against the database.
// Run it with: dotnet run draft.cs
// The arguments are a database file, the file to write, and what the names begin with.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.8

using ScOWL.Api;

string databaseFile = args.Length > 0 ? args[0] : "shop.db";
string draftFile = args.Length > 1 ? args[1] : "shop.ttl";
string[] baseAddress = args.Length > 2 ? ["--base", args[2]] : [];
string[] database = ["--database", "sqlite", "--connection", databaseFile];
ScOWLClient scowl = ScOWLClients.CreateDefault();

ScOWLResult draft = await scowl.RunAsync(["draft", .. database, .. baseAddress]);
Console.Error.Write(draft.StandardError);

// Write only a draft that was made, so that a failure leaves an older file as it was.
if (draft.ExitCode != 0)
{
    return draft.ExitCode;
}

File.WriteAllText(draftFile, draft.StandardOutput);
Console.WriteLine($"Written: {draftFile}");

ScOWLResult check = await scowl.RunAsync(["check", "--ontology", draftFile, .. database]);
Console.Write(check.StandardOutput);
Console.Error.Write(check.StandardError);
return check.ExitCode;
