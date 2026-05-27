using System;
using System.Text;
using Domain.Entities;
using ConsoleApp;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

var state = new AppState();


state.Disciplines.Add(new OopDiscipline());
state.Disciplines.Add(new ArchitectureDiscipline());
state.Disciplines.Add(new EnglishDiscipline());


foreach (var d in state.Disciplines)
{
    d.OnActivityCompleted += (_, msg) =>
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("[✓] " + msg);
        Console.ResetColor();
    };
    d.OnError += (_, msg) =>
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("[✗] " + msg);
        Console.ResetColor();
    };
}

var menu = new MainMenu(state);
menu.Run();