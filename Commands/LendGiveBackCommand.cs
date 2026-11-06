using Library.Services;
using Library.Utils;

namespace Library.Commands;

public class LendGiveBackCommand : MyICommand
{
    private readonly ILibraryService _manager;

    private void DisplayActiveRentals()
    {
        var rentals = _manager.FetchActiveRentals();
        if (rentals.Count == 0)
        {
            Console.WriteLine("Немає активних видач.");
            return;
        }
        var nowVal = DateTime.Now;
        foreach (var rental in rentals)
        {
            var penalty = rental.CalculatePenalty(nowVal);
            var penaltyText = penalty > 0 ? $" [ПРОСТРОЧЕНО, штраф: {penalty:0.00} грн]" : "";
            Console.WriteLine($"{rental}{penaltyText}");
        }
    }

    private void ReturnBook()
    {
        var rentalId = ConsoleTools.MyReadInt("ID видачі", 1);
        var penalty = _manager.ReturnBook(rentalId, DateTime.Now);
        var msgVal = penalty > 0
            ? $"Книгу повернено. Нараховано штраф: {penalty:0.00} грн."
            : "Книгу повернено вчасно, штраф відсутній.";
        ConsoleTools.OutputSuccess(msgVal);
    }

    /// <summary>
    /// Runs the book issue and return submenu.
    /// </summary>
    public void Perform()
    {
        while (true)
        {
            ConsoleTools.OutputHeader("Видача й повернення книг");
            Console.WriteLine("1. Активні видачі\n2. Видати книгу\n3. Повернути книгу\n0. Назад");
            Console.Write("> ");

            var choiceVal = Console.ReadLine()?.Trim();
            if (choiceVal == "0") return;

            try
            {
                switch (choiceVal)
                {
                    case "1": DisplayActiveRentals(); break;
                    case "2": IssueBook(); break;
                    case "3": ReturnBook(); break;
                    default: ConsoleTools.OutputError("Невідомий пункт меню."); break;
                }
            }
            catch (Exception exx) when (exx is ArgumentException or InvalidOperationException)
            {
                ConsoleTools.OutputError(exx.Message);
            }
        }
    }

    public LendGiveBackCommand(ILibraryService manager) => _manager = manager;

    private void IssueBook()
    {
        var code = ConsoleTools.MyReadRequiredString("ISBN книги");
        var ticketNum = ConsoleTools.MyReadInt("Номер квитка читача", 1);
        var rental = _manager.IssueBook(code, ticketNum, DateTime.Now);
        ConsoleTools.OutputSuccess($"Книгу видано (видача #{rental.Id}). Термін повернення: {rental.DueAt:yyyy-MM-dd}.");
    }

    public string Title => "Видача й повернення";
}
