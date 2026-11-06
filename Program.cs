using Library.Commands;
using Library.Factories;
using Library.Services;
using Library.Storage;
using Library.Utils;

namespace Library;

public static class Program
{
    /// <summary>
    /// Application entry point. Initializes dependencies and runs the main console menu.
    /// </summary>
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        IRepository store = new JsonStore("library_data.json");
        var factoryVal = new MyLibraryEntityFactory();
        ILibraryService manager = new LibraryManager(store, factoryVal);

        var commandsVal = new Dictionary<string, MyICommand>
        {
            ["1"] = new ManageVolumesCommand(manager, factoryVal),
            ["2"] = new ManageMembersCommand(manager, factoryVal),
            ["3"] = new LendGiveBackCommand(manager),
            ["4"] = new FindVolumesCommand(manager),
            ["5"] = new SummaryCommand(manager)
        };

        while (true)
        {
            ConsoleTools.OutputHeader("Бібліотека");
            foreach (var (keyVal, commandVal) in commandsVal)
            {
                Console.WriteLine($"{keyVal}. {commandVal.Title}");
            }

            Console.WriteLine("0. Вихід");
            Console.Write("> ");

            var choiceVal = Console.ReadLine()?.Trim();
            if (choiceVal == "0" || choiceVal is null)
            {
                break;
            }

            if (commandsVal.TryGetValue(choiceVal, out var selectedCommandVal))
            {
                try
                {
                    selectedCommandVal.Perform();
                }
                catch (Exception exx)
                {
                    ConsoleTools.OutputError($"Несподівана помилка: {exx.Message}");
                }
            }
            else
            {
                ConsoleTools.OutputError("Невірний пункт меню. Оберіть число від 0 до 5.");
            }
        }
    }
}
