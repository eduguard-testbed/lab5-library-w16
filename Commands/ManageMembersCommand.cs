using Library.Factories;
using Library.Services;
using Library.Utils;

namespace Library.Commands;

public class ManageMembersCommand : MyICommand
{

    public ManageMembersCommand(ILibraryService manager, MyLibraryEntityFactory factoryVal)
    {
        _manager = manager;
        _factoryVal = factoryVal;
    }

    public string Title => "Читачі";

    private void AddReader()
    {
        var ticketNum = ConsoleTools.MyReadInt("Номер читацького квитка", 1);
        var fullLabel = ConsoleTools.MyReadRequiredString("ПІБ");
        var tel = ConsoleTools.MyReadRequiredString("Телефон");

        var member = _factoryVal.CreateMember(ticketNum, fullLabel, tel, DateTime.Now);
        _manager.AddReader(member);
        ConsoleTools.OutputSuccess($"Читача {member.FullName} додано.");
    }

    private void EraseMember()
    {
        var ticketNum = ConsoleTools.MyReadInt("Введіть номер квитка для видалення", 1);
        _manager.RemoveReader(ticketNum);
        ConsoleTools.OutputSuccess("Читача видалено.");
    }
    private readonly ILibraryService _manager;

    private void EditMember()
    {
        var ticketNum = ConsoleTools.MyReadInt("Введіть номер квитка для редагування", 1);
        var existingVal = _manager.FetchMember(ticketNum);
        if (existingVal is null)
        {
            ConsoleTools.OutputError($"Читача з квитком #{ticketNum} не знайдено.");
            return;
        }

        Console.WriteLine("Натисніть Enter, щоб залишити поточне значення.");
        var fullLabel = ConsoleTools.MyReadStringWithDefault("ПІБ", existingVal.FullName);
        var tel = ConsoleTools.MyReadStringWithDefault("Телефон", existingVal.Phone);

        _manager.UpdateReader(_factoryVal.CreateMember(existingVal.CardNumber, fullLabel, tel, existingVal.RegisteredAt));
        ConsoleTools.OutputSuccess("Дані читача оновлено.");
    }

    private void DisplayAllMembers()
    {
        var members = _manager.FetchAllMembers();
        if (members.Count == 0)
        {
            Console.WriteLine("Список читачів порожній.");
            return;
        }
        foreach (var member in members)
            Console.WriteLine(member);
    }
    private readonly MyLibraryEntityFactory _factoryVal;

    /// <summary>
    /// Runs the reader management submenu.
    /// </summary>
    public void Perform()
    {
        while (true)
        {
            ConsoleTools.OutputHeader("Керування читачами");
            Console.WriteLine("1. Показати всіх читачів\n2. Додати читача\n3. Редагувати читача\n4. Видалити читача\n0. Назад");
            Console.Write("> ");

            var choiceVal = Console.ReadLine()?.Trim();
            if (choiceVal == "0") return;

            try
            {
                switch (choiceVal)
                {
                    case "1": DisplayAllMembers(); break;
                    case "2": AddReader(); break;
                    case "3": EditMember(); break;
                    case "4": EraseMember(); break;
                    default: ConsoleTools.OutputError("Невідомий пункт меню."); break;
                }
            }
            catch (Exception exx) when (exx is ArgumentException or InvalidOperationException)
            {
                ConsoleTools.OutputError(exx.Message);
            }
        }
    }
}
