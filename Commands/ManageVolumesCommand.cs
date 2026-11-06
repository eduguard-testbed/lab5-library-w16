using Library.Factories;
using Library.Services;
using Library.Utils;

namespace Library.Commands;

public class ManageVolumesCommand : MyICommand
{

    private void EraseVolume()
    {
        var code = ConsoleTools.MyReadRequiredString("Введіть ISBN книги для видалення");
        _manager.RemoveBook(code);
        ConsoleTools.OutputSuccess("Книгу видалено.");
    }

    public string Title => "Книги";

    private void AddBook()
    {
        var code = ConsoleTools.MyReadRequiredString("ISBN");
        var heading = ConsoleTools.MyReadRequiredString("Назва");
        var writer = ConsoleTools.MyReadRequiredString("Автор");
        var yr = ConsoleTools.MyReadInt("Рік видання", 1450, DateTime.Now.Year + 1);
        var category = ConsoleTools.MyReadRequiredString("Жанр");
        var copiesVal = ConsoleTools.MyReadInt("Кількість примірників", 0);

        var volume = _factoryVal.CreateVolume(code, heading, writer, yr, category, copiesVal);
        _manager.AddBook(volume);
        ConsoleTools.OutputSuccess($"Книгу \"{volume.Title}\" додано.");
    }
    private readonly ILibraryService _manager;

    public ManageVolumesCommand(ILibraryService manager, MyLibraryEntityFactory factoryVal)
    {
        _manager = manager;
        _factoryVal = factoryVal;
    }

    private void EditVolume()
    {
        var code = ConsoleTools.MyReadRequiredString("Введіть ISBN книги для редагування");
        var existingVal = _manager.FetchVolume(code);
        if (existingVal is null)
        {
            ConsoleTools.OutputError($"Книгу з ISBN {code} не знайдено.");
            return;
        }

        Console.WriteLine("Натисніть Enter, щоб залишити поточне значення.");
        var heading = ConsoleTools.MyReadStringWithDefault("Назва", existingVal.Title);
        var writer = ConsoleTools.MyReadStringWithDefault("Автор", existingVal.Author);
        var yr = ConsoleTools.MyReadIntWithDefault("Рік видання", existingVal.Year, 1450, DateTime.Now.Year + 1);
        var category = ConsoleTools.MyReadStringWithDefault("Жанр", existingVal.Genre);
        var copiesVal = ConsoleTools.MyReadIntWithDefault("Кількість примірників", existingVal.Copies, 0);

        _manager.UpdateBook(_factoryVal.CreateVolume(existingVal.Isbn, heading, writer, yr, category, copiesVal));
        ConsoleTools.OutputSuccess("Дані книги оновлено.");
    }

    /// <summary>
    /// Runs the book management submenu.
    /// </summary>
    public void Perform()
    {
        while (true)
        {
            ConsoleTools.OutputHeader("Керування книгами");
            Console.WriteLine("1. Показати всі книги\n2. Додати книгу\n3. Редагувати книгу\n4. Видалити книгу\n0. Назад");
            Console.Write("> ");

            var choiceVal = Console.ReadLine()?.Trim();
            if (choiceVal == "0") return;

            try
            {
                switch (choiceVal)
                {
                    case "1": DisplayAllVolumes(); break;
                    case "2": AddBook(); break;
                    case "3": EditVolume(); break;
                    case "4": EraseVolume(); break;
                    default: ConsoleTools.OutputError("Невідомий пункт меню."); break;
                }
            }
            catch (Exception exx) when (exx is ArgumentException or InvalidOperationException)
            {
                ConsoleTools.OutputError(exx.Message);
            }
        }
    }

    private void DisplayAllVolumes()
    {
        var volumes = _manager.FetchAllVolumes();
        if (volumes.Count == 0)
        {
            Console.WriteLine("Каталог книг порожній.");
            return;
        }
        foreach (var volume in volumes)
            Console.WriteLine($"{volume} (вільно: {_manager.FetchAvailableCopies(volume.Isbn)})");
    }
    private readonly MyLibraryEntityFactory _factoryVal;
}
