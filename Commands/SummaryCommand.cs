using Library.Services;
using Library.Utils;

namespace Library.Commands;

public class SummaryCommand : MyICommand
{

    public SummaryCommand(ILibraryService manager) => _manager = manager;

    /// <summary>
    /// Displays library statistics: top books, overdue readers, average loan duration, and monthly loans.
    /// </summary>
    public void Perform()
    {
        ConsoleTools.OutputHeader("Статистика бібліотеки");

        Console.WriteLine("1) Топ-5 найпопулярніших книг:");
        var popularVal = _manager.FetchTopPopularVolumes(5);
        if (popularVal.Count == 0)
            Console.WriteLine("   Немає даних про книги.");
        else
            for (var ix = 0; ix < popularVal.Count; ix++)
                Console.WriteLine($"   {ix + 1}. \"{popularVal[ix].Title}\" ({popularVal[ix].Author}) — видач: {popularVal[ix].RentalTotal}");

        Console.WriteLine("\n2) Читачі з простроченими книгами:");
        var late = _manager.FetchLateMembers(DateTime.Now);
        if (late.Count == 0)
            Console.WriteLine("   Прострочених повернень немає.");
        else
            foreach (var rx in late)
                Console.WriteLine($"   Квиток #{rx.CardNumber} {rx.FullName}: книг — {rx.LateVolumesTotal}, штраф — {rx.SumPenalty:0.00} грн");

        Console.WriteLine($"\n3) Середня тривалість видачі: {_manager.FetchAverageRentalDurationDayCount():0.0} дн.");

        Console.WriteLine();
        var yr = ConsoleTools.MyReadIntWithDefault("Рік для помісячної статистики", DateTime.Now.Year, 1900, 2100);
        Console.WriteLine($"4) Кількість видач за місяцями ({yr} рік):");
        foreach (var statVal in _manager.FetchMonthlyRentalCounts(yr))
            Console.WriteLine($"   Місяць {statVal.Month:00}: {statVal.RentalTotal}");
    }
    private readonly ILibraryService _manager;

    public string Title => "Статистика";
}
