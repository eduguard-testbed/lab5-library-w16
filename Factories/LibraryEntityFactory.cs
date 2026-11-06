using Library.Models;
using Library.Storage;
using Library.Strategies;

namespace Library.Factories;

public class MyLibraryEntityFactory
{
    /// <summary>
    /// Creates a normalized Book instance.
    /// </summary>
    public Book CreateVolume(string code, string heading, string writer, int yr, string category, int copiesVal)
    {
        return new Book
        {
            Isbn = code.Trim(),
            Title = heading.Trim(),
            Author = writer.Trim(),
            Year = yr,
            Genre = category.Trim(),
            Copies = copiesVal
        };
    }

    /// <summary>
    /// Creates a sorting strategy by its key name.
    /// </summary>
    public IVolumeOrderStrategy CreateOrderStrategy(string? orderBy)
    {
        var keyVal = (orderBy ?? "title").Trim().ToLowerInvariant();
        return keyVal switch
        {
            "author" or "автор" or "2" => new WriterOrderStrategy(),
            "year" or "рік" or "3" => new YrOrderStrategy(),
            _ => new HeadingOrderStrategy()
        };
    }

    /// <summary>
    /// Generates fictional sample data for initial library testing.
    /// </summary>
    public LibraryData CreateSampleInfo(DateTime todayVal)
    {
        var info = new LibraryData();

        info.Books.AddRange(new[]
        {
            CreateVolume("978-0-00-000001-1", "Алгоритми на практиці", "О. Коваленко", 2021, "Програмування", 3),
            CreateVolume("978-0-00-000002-2", "Основи баз даних", "М. Ткаченко", 2019, "Бази даних", 2),
            CreateVolume("978-0-00-000003-3", "Шаблони проєктування", "І. Савченко", 2022, "Програмування", 4),
            CreateVolume("978-0-00-000004-4", "Мережеві протоколи", "В. Мельник", 2018, "Мережі", 2),
            CreateVolume("978-0-00-000005-5", "Дискретна математика", "Д. Лисенко", 2020, "Математика", 3),
            CreateVolume("978-0-00-000006-6", "Чиста архітектура коду", "Н. Бондаренко", 2023, "Програмування", 2)
        });

        info.Readers.AddRange(new[]
        {
            CreateMember(1001, "Петро Коваль", "000-000-0101", todayVal.AddMonths(-6)),
            CreateMember(1002, "Олена Савчук", "000-000-0102", todayVal.AddMonths(-4)),
            CreateMember(1003, "Дмитро Бондар", "000-000-0103", todayVal.AddMonths(-2))
        });

        var rental1 = CreateRental(1, "978-0-00-000001-1", 1001, todayVal.AddDays(-25));
        rental1.ReturnedAt = todayVal.AddDays(-15);

        var rental2 = CreateRental(2, "978-0-00-000003-3", 1001, todayVal.AddDays(-20));
        // Still active and overdue by 6 days
        var rental3 = CreateRental(3, "978-0-00-000002-2", 1002, todayVal.AddDays(-10));
        rental3.ReturnedAt = todayVal.AddDays(-3);

        var rental4 = CreateRental(4, "978-0-00-000001-1", 1002, todayVal.AddDays(-5));
        var rental5 = CreateRental(5, "978-0-00-000005-5", 1003, todayVal.AddDays(-18));

        info.Loans.AddRange(new[] { rental1, rental2, rental3, rental4, rental5 });
        return info;
    }

    /// <summary>
    /// Creates a normalized Reader instance.
    /// </summary>
    public Reader CreateMember(int ticketNum, string fullLabel, string tel, DateTime registeredAtVal)
    {
        return new Reader
        {
            CardNumber = ticketNum,
            FullName = fullLabel.Trim(),
            Phone = tel.Trim(),
            RegisteredAt = registeredAtVal
        };
    }

    /// <summary>
    /// Creates a new Loan instance with a 14-day due date.
    /// </summary>
    public Loan CreateRental(int idx, string code, int ticketNum, DateTime lentAt)
    {
        return new Loan
        {
            Id = idx,
            Isbn = code.Trim(),
            CardNumber = ticketNum,
            IssuedAt = lentAt,
            DueAt = lentAt.AddDays(Loan.DefaultRentalDayCount),
            ReturnedAt = null
        };
    }
}
