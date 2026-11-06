using Library.Services;
using Library.Utils;

namespace Library.Commands;

public class FindVolumesCommand : MyICommand
{

    public string Title => "Пошук";
    private readonly ILibraryService _manager;

    public FindVolumesCommand(ILibraryService manager) => _manager = manager;

    /// <summary>
    /// Prompts for search filters and sorting strategy, then displays matching books.
    /// </summary>
    public void Perform()
    {
        ConsoleTools.OutputHeader("Пошук книг");
        Console.WriteLine("Залиште поле порожнім, щоб не фільтрувати за ним.");

        var textVal = ConsoleTools.MyReadOptionalString("Частина назви або автора");
        var yr = ConsoleTools.MyReadOptionalInt("Рік видання");
        var category = ConsoleTools.MyReadOptionalString("Жанр");

        Console.WriteLine("Сортування: 1 - за назвою, 2 - за автором, 3 - за роком");
        var orderEntered = ConsoleTools.MyReadOptionalString("Оберіть сортування [1]");
        var orderBy = orderEntered switch { "2" or "author" => "author", "3" or "year" => "year", _ => "title" };

        var outcomes = _manager.SearchBooks(textVal, yr, category, orderBy);
        if (outcomes.Count == 0)
        {
            Console.WriteLine("\nЗа вашим запитом книг не знайдено.");
            return;
        }

        Console.WriteLine($"\nЗнайдено книг: {outcomes.Count}");
        foreach (var volume in outcomes)
            Console.WriteLine($"{volume} (вільно: {_manager.FetchAvailableCopies(volume.Isbn)})");
    }
}
