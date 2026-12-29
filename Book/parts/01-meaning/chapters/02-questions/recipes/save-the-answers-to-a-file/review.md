<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: save-the-answers-to-a-file

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed, uncommitted files in the working tree after commit e2c92f3, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. No paragraph has more than 60 words. `run.sh`, twice in one folder, and `run.ps1` in PowerShell 7 wrote the expected file in new folders. The new link opens.

Outcome of the first review: all five findings are fixed, and nothing new was found.

- The line with `&& move /y new.csv stores.csv` was run as written, with the options of the Solution in place of the dots, in `cmd.exe` and through `cmd /c "..."` from Windows PowerShell 5.1. After a refused question, `stores.csv` was as before, and the exit code was 1. After a good one it had the new answers, in UTF-8, byte for byte those of PowerShell 7.
- The same with `mv` was right in Git Bash.

Things to know, and no findings: `run.ps1` in Windows PowerShell 5.1 writes `stores.csv` in UTF-16, 134 bytes in place of 66, as the Discussion says of `>` there.

Not tried: Linux, macOS, PowerShell before 7.4, another code page, PostgreSQL and SQL Server.

## First review

Verdict: send back, for findings 1 and 2. The command of the Solution is right in `cmd.exe`, Git Bash and PowerShell 7.

By a separate agent, which did not write the recipe, 2026-12-29, on the uncommitted files in the working tree after commit e2c92f3, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. No paragraph has more than 60 words. The cited links open. The run scripts were not generated yet. Each shell was tried with code page 437, the default of this console: `cmd.exe`, Git Bash, PowerShell 7.7.1 and Windows PowerShell 5.1. The files were compared byte for byte.

1. Fixed. Moderate, items 1, 5: the paragraph on Windows PowerShell 5.1 says too little. `>` there changes the whole file and not only the accents: it is written in UTF-16, 134 bytes in place of 66. A file without any accent is changed too, and `grep Delft` finds nothing in it. A reader without accents will think that all is well. To satisfy: "In Windows PowerShell 5.1, the one that comes with Windows, `>` writes the file in another encoding, UTF-16, and spoils letters with an accent: `Zoë` is no longer `Zoë`. A program that expects UTF-8 cannot read the file, with accents or without. Put the command in `cmd /c "..."` there."
2. Fixed. Moderate, items 1, 8: "look at the exit code, and only then put it in the place of the old one" does not say how, and the way differs in each shell. To satisfy, add: "`&&` does that: `scowl ask ... > new.csv && move /y new.csv stores.csv` in `cmd.exe`, and `mv` in place of `move /y` on Linux and macOS. In Windows PowerShell 5.1, put all of it in `cmd /c "..."`." Tried in 5.1 through `cmd /c`: a refused question left the old file as it was, and a good one replaced it. In PowerShell 7, `&& Move-Item -Force new.csv stores.csv` did the same. Add a case with the refused question.
3. Fixed. Minor, item 5: "PowerShell 7 ... leave the file as it is" is true only from 7.4. Microsoft's page about_Redirection says that 7.4 changed `>` for the output of a program, and keeps the bytes since then. To satisfy: "PowerShell 7.4 and later, `cmd.exe` and the shells of Linux and macOS leave the file as it is." Cite the page: https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_redirection
4. Fixed. Minor, item 4: the case `json` does not test its claim. `"name"[\s\S]*Town, Wheels` also matches an answer that has a city. To satisfy: `stdout-matches: '"bindings":\[\s*\{"name":\{"type":"literal","value":"Town, Wheels"\}\}\s*\]'`.
5. Fixed. Minor, item 4: no case can show what the PowerShells do, and the recipe does not say how that is known. To satisfy, add to the last paragraph: "The two PowerShells were tried by hand, on Windows."

Checked and right:

- The file has the bytes of `scowl`, with `Zoë` in UTF-8, in `cmd.exe`, Git Bash and PowerShell 7.7.1, and through `cmd /c "..."` in both PowerShells.
- A question that fails leaves an empty file, with exit code 1, in all four. The message is on the screen.
- With `--most-answers 1`, the file has one answer, the exit code is 0, and the message is not in the file.
- Without that option there was no limit: about 200,000 answers were all in the output.
- The name with a comma is in quotation marks, and the JSON leaves out the missing city.
- The recipes in See Also have what is said of them.

Not tried: Linux, macOS, PowerShell before 7.4, another code page, PostgreSQL and SQL Server.
