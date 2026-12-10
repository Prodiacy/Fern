using System;
using System.IO;
using System.Diagnostics;
using Spectre.Console;

namespace Fern
{
    static class Program
    {

        static void Main(string[] args)
        {
            AnsiConsole.MarkupLine("[Purple]Fern, Create git repositories easily. Run git commands easily[/]");
            var table = new Table()
            .AddColumn("Features")
            .AddColumn("Commands")
            .AddRow("[purple]Create A Git Repository[/]", "Fern Create")
            .AddRow("[purple]Add .gitIgnore[/]", "Fern .gitignore")
            .AddRow("[purple]Commit And Push To Your Github Repository[/]", "Fern upload \"Added something\" ")
            .AddRow("[purple]Delete a .gitignore file[/]", "Fern rmgitignore");
            AnsiConsole.Write(table);

            string cdir = Directory.GetCurrentDirectory();



            if (args.Length > 0)
            {
                args[0] = args[0].ToUpper();

                #region Creating
                if (args[0] == "CREATE")
                {
                    if (AnsiConsole.Confirm("[purple]Are you sure you want to initialize a repository in this directory?[/]"))
                    {

                        string type = AnsiConsole.Prompt(
                          new SelectionPrompt<string>()
                          .Title("[purple]What kind of project is this?[/]")
                          .AddChoices("VSCode", "Other"));

                        string currentDir = Directory.GetCurrentDirectory();
                        string gitfolder = Path.Combine(currentDir, ".git");

                        if (Directory.Exists(gitfolder))
                        {
                            AnsiConsole.MarkupLine("[purple]A git repo already exists in this directory.[/]");
                            return;
                        }


                        string repo = AnsiConsole.Ask<string>("[purple]Remote origin link: [/]");

                        Run("git init && git branch -M main");
                        AnsiConsole.MarkupLine("[purple]Created empty git repository, git branch -M main[/]");

                        if (type == "VSCode")
                        {
                            File.AppendAllLines(".gitignore", new[] { "bin/", "obj/" });
                            AnsiConsole.MarkupLine("[purple]added gitignore file for obj and bin folders.[/]");
                        }

                        Run("git add .");
                        Run($"git remote add origin {repo}");
                        AnsiConsole.MarkupLine("[purple]added remote origin and git add .[/]");

                        if (Directory.Exists(gitfolder))
                        {
                            AnsiConsole.MarkupLine("[purple]Success[/]");
                            if (type != "VSCode")
                            {
                                AnsiConsole.MarkupLine("[purple]This isnt a visual studio code project. A gitignore file has not automatically be created. Run Fern .gitignore to create one.[/]");
                            }
                        }
                        else if (!Directory.Exists(gitfolder))
                        {
                            AnsiConsole.MarkupLine("[purple]Failed[/]");
                        }
                    }
                }
                #endregion Creating

                #region Uploading
                if (args[0] == "UPLOAD" && args.Length >= 2)
                {
                    if (AnsiConsole.Confirm($"[purple]Are you sure you want to upload to the current repository {cdir} to github?[/]"))
                    {
                        Run("git pull");
                        Run($"git add . && git commit -m \"{args[1]}\"");
                        Run("git push -u origin main");
                        AnsiConsole.MarkupLine("[purple]Done[/]");
                    }
                }
                #endregion Uploading

                #region .gitignore Creation
                if (args[0] == ".GITIGNORE")
                {
                    if (AnsiConsole.Confirm($"[purple]Are you sure you want to create a .gitignore in {cdir}?[/]"))
                    {
                        while (true)
                        {
                            string ignore = AnsiConsole.Ask<string>("[purple]What file/folder do you want to add to .gitignore? (E.G bin/ or bigfile/ or type done to finish):[/]");

                            if (ignore.ToUpper() == "DONE") break;

                            string fileorfolder = Path.Combine(cdir, ignore);
                            if (!File.Exists(fileorfolder) && !Directory.Exists(fileorfolder)) { AnsiConsole.MarkupLine($"[purple]{fileorfolder} does not exist. Are you sure thats the right file/folder?[/]"); continue; }



                            File.AppendAllLines(".gitignore", new[] { ignore });
                            AnsiConsole.MarkupLine("[purple]Added.[/]");
                        }
                    }
                }
                #endregion .gitignore Creation

                #region .gitignore Removal
                if (args[0] == "RMGITIGNORE")
                {
                    string currentDir = Directory.GetCurrentDirectory();
                    string gitignore = Path.Combine(currentDir, ".gitignore");
                    if(File.Exists(gitignore))
                    {
                        if(AnsiConsole.Confirm($"[purple] Are you sure you want to remove the .gitignore file inside of {cdir}?[/]"))
                        {
                            File.Delete(gitignore);
                        }
                    }
                    else if (!File.Exists(gitignore))
                    {
                        AnsiConsole.Markup($"[purple]Theres not a .gitignore inside of {cdir} to delete[/]");
                    }
                }
                #endregion .gitignore Removal
            }
        }

        #region Rungitcommands
        static void Run(string command)
        {
            if (OperatingSystem.IsWindows())
            {
                Process.Start("cmd.exe", new[] { "/c", command })!.WaitForExit();
            }
            else if (OperatingSystem.IsLinux())
            {
                Process.Start("bash", new[] { "-c", command })!.WaitForExit();
            }
        }
        #endregion Rungitcommands
    }
}

