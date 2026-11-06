using Library.Factories;
using Library.Models;
using Library.Storage;

namespace Library.Services;

public class LibraryManager : ILibraryService
{

    public LibraryManager(IRepository store, MyLibraryEntityFactory factoryVal, bool seedIfEmptyVal = true)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _factoryVal = factoryVal ?? throw new ArgumentNullException(nameof(factoryVal));
        _info = _store.Load();

        if (seedIfEmptyVal && _info.Books.Count == 0 && _info.Readers.Count == 0 && _info.Loans.Count == 0)
        {
            _info = _factoryVal.CreateSampleInfo(DateTime.Now);
            _store.Save(_info);
        }
    }

    /// <summary>Returns all active (unreturned) loans ordered by due date.</summary>
    public IReadOnlyList<Loan> FetchActiveRentals() =>
        _info.Loans.Where(lx => !lx.IsGivenBack).OrderBy(lx => lx.DueAt).ToList();

    private int TotalActiveRentalsForMember(int ticketNum) =>
        _info.Loans.Count(lx => !lx.IsGivenBack && lx.CardNumber == ticketNum);

    /// <summary>Registers a new reader after validating fields and card number uniqueness.</summary>
    public void AddReader(Reader member)
    {
        ArgumentNullException.ThrowIfNull(member);
        VerifyMember(member);

        if (LookupMemberByTicket(member.CardNumber) is not null)
            throw new InvalidOperationException($"Читач із номером квитка #{member.CardNumber} вже існує.");

        var regMoment = member.RegisteredAt == default ? DateTime.Now : member.RegisteredAt;
        _info.Readers.Add(_factoryVal.CreateMember(member.CardNumber, member.FullName, member.Phone, regMoment));
        _store.Save(_info);
    }

    /// <summary>Removes a reader if they have no unreturned books.</summary>
    public void RemoveReader(int ticketNum)
    {
        var existingVal = LookupMemberByTicket(ticketNum)
            ?? throw new InvalidOperationException($"Читача з квитком #{ticketNum} не знайдено.");

        if (TotalActiveRentalsForMember(ticketNum) > 0)
            throw new InvalidOperationException("Не можна видалити читача, який має невернуті книги.");

        _info.Readers.Remove(existingVal);
        _store.Save(_info);
    }
    private readonly LibraryData _info;

    private static void VerifyMember(Reader member)
    {
        if (member.CardNumber <= 0)
            throw new ArgumentException("Номер квитка має бути додатним числом.");

        MyRequireNonEmpty(member.FullName, "ПІБ читача не може бути порожнім.");
        MyRequireNonEmpty(member.Phone, "Телефон читача не може бути порожнім.");
    }

    /// <summary>Returns loan counts for all 12 months of the specified year.</summary>
    public IReadOnlyList<MonthlyRentalStat> FetchMonthlyRentalCounts(int yr)
    {
        var byMonthVal = _info.Loans
            .Where(lx => lx.IssuedAt.Year == yr)
            .GroupBy(lx => lx.IssuedAt.Month)
            .ToDictionary(gx => gx.Key, gx => gx.Count());

        return Enumerable.Range(1, 12)
            .Select(mx => new MonthlyRentalStat { Month = mx, RentalTotal = byMonthVal.GetValueOrDefault(mx, 0) })
            .ToList();
    }

    /// <summary>Finds a reader by card number or returns null.</summary>
    public Reader? FetchMember(int ticketNum) => LookupMemberByTicket(ticketNum);

    /// <summary>Returns the average duration in days across all returned loans.</summary>
    public double FetchAverageRentalDurationDayCount()
    {
        var givenBack = _info.Loans.Where(lx => lx.ReturnedAt.HasValue).ToList();
        return givenBack.Count == 0
            ? 0
            : givenBack.Average(lx => Math.Max(0, (lx.ReturnedAt!.Value.Date - lx.IssuedAt.Date).TotalDays));
    }

    private readonly IRepository _store;

    private static void MyRequireNonEmpty(string val, string messageVal)
    {
        if (string.IsNullOrWhiteSpace(val))
            throw new ArgumentException(messageVal);
    }

    /// <summary>Searches books by title/author text, year, and genre, and sorts them using a strategy.</summary>
    public IReadOnlyList<Book> SearchBooks(string? textVal, int? yr, string? category, string orderBy)
    {
        IEnumerable<Book> queryVal = _info.Books;

        if (!string.IsNullOrWhiteSpace(textVal))
        {
            var termVal = textVal.Trim();
            queryVal = queryVal.Where(bx =>
                bx.Title.Contains(termVal, StringComparison.CurrentCultureIgnoreCase) ||
                bx.Author.Contains(termVal, StringComparison.CurrentCultureIgnoreCase));
        }
        if (yr.HasValue)
            queryVal = queryVal.Where(bx => bx.Year == yr.Value);
        if (!string.IsNullOrWhiteSpace(category))
            queryVal = queryVal.Where(bx => bx.Genre.Contains(category.Trim(), StringComparison.CurrentCultureIgnoreCase));

        return _factoryVal.CreateOrderStrategy(orderBy).Order(queryVal);
    }

    /// <summary>Marks a loan as returned and returns the calculated overdue fine.</summary>
    public decimal ReturnBook(int rentalId, DateTime nowVal)
    {
        var rental = _info.Loans.FirstOrDefault(lx => lx.Id == rentalId)
            ?? throw new InvalidOperationException($"Видачу #{rentalId} не знайдено.");

        if (rental.IsGivenBack)
            throw new InvalidOperationException($"Видача #{rentalId} вже була повернена {rental.ReturnedAt:yyyy-MM-dd}.");

        rental.ReturnedAt = nowVal;
        var penalty = rental.CalculatePenalty(nowVal);
        _store.Save(_info);
        return penalty;
    }

    /// <summary>Returns all books ordered by title.</summary>
    public IReadOnlyList<Book> FetchAllVolumes() =>
        _info.Books.OrderBy(bx => bx.Title, StringComparer.CurrentCultureIgnoreCase).ToList();

    /// <summary>Returns the number of available copies for the specified ISBN.</summary>
    public int FetchAvailableCopies(string code)
    {
        var volume = FetchVolume(code);
        return volume is null ? 0 : Math.Max(0, volume.Copies - TotalActiveRentalsForVolume(volume.Isbn));
    }

    /// <summary>Returns the top N most popular books based on total loan count.</summary>
    public IReadOnlyList<PopularVolumeStat> FetchTopPopularVolumes(int total)
    {
        if (total <= 0) return Array.Empty<PopularVolumeStat>();

        var rentalCounts = _info.Loans
            .GroupBy(lx => lx.Isbn, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(gx => gx.Key, gx => gx.Count(), StringComparer.OrdinalIgnoreCase);

        return _info.Books
            .Select(bx => new PopularVolumeStat
            {
                Isbn = bx.Isbn,
                Title = bx.Title,
                Author = bx.Author,
                RentalTotal = rentalCounts.GetValueOrDefault(bx.Isbn, 0)
            })
            .OrderByDescending(sx => sx.RentalTotal)
            .ThenBy(sx => sx.Title, StringComparer.CurrentCultureIgnoreCase)
            .Take(total)
            .ToList();
    }

    private static void VerifyVolume(Book volume)
    {
        MyRequireNonEmpty(volume.Isbn, "ISBN не може бути порожнім.");
        MyRequireNonEmpty(volume.Title, "Назва книги не може бути порожнім.");
        MyRequireNonEmpty(volume.Author, "Автор не може бути порожнім.");
        MyRequireNonEmpty(volume.Genre, "Жанр не може бути порожнім.");

        if (volume.Year < 1450 || volume.Year > DateTime.Now.Year + 1)
            throw new ArgumentException($"Некоректний рік видання: {volume.Year}.");
        if (volume.Copies < 0)
            throw new ArgumentException("Кількість примірників не може бути від'ємною.");
    }

    private int TotalActiveRentalsForVolume(string code) =>
        _info.Loans.Count(lx => !lx.IsGivenBack && string.Equals(lx.Isbn, code, StringComparison.OrdinalIgnoreCase));

    /// <summary>Removes a book if none of its copies are currently loaned out.</summary>
    public void RemoveBook(string code)
    {
        MyRequireNonEmpty(code, "ISBN не може бути порожнім.");
        var existingVal = LookupVolumeByCode(code.Trim())
            ?? throw new InvalidOperationException($"Книгу з ISBN {code} не знайдено.");

        if (TotalActiveRentalsForVolume(existingVal.Isbn) > 0)
            throw new InvalidOperationException("Не можна видалити книгу, яка зараз видана читачеві.");

        _info.Books.Remove(existingVal);
        _store.Save(_info);
    }

    /// <summary>Updates an existing reader's full name and phone number.</summary>
    public void UpdateReader(Reader member)
    {
        ArgumentNullException.ThrowIfNull(member);
        VerifyMember(member);

        var existingVal = LookupMemberByTicket(member.CardNumber)
            ?? throw new InvalidOperationException($"Читача з квитком #{member.CardNumber} не знайдено.");

        existingVal.FullName = member.FullName.Trim();
        existingVal.Phone = member.Phone.Trim();
        if (member.RegisteredAt != default)
            existingVal.RegisteredAt = member.RegisteredAt;

        _store.Save(_info);
    }

    /// <summary>Returns readers with overdue active loans and their total accrued fines.</summary>
    public IReadOnlyList<LateMemberStat> FetchLateMembers(DateTime nowVal)
    {
        return _info.Loans
            .Where(lx => !lx.IsGivenBack && lx.IsLate(nowVal))
            .GroupBy(lx => lx.CardNumber)
            .Select(gx => new LateMemberStat
            {
                CardNumber = gx.Key,
                FullName = LookupMemberByTicket(gx.Key)?.FullName ?? $"Невідомий (#{gx.Key})",
                LateVolumesTotal = gx.Count(),
                SumPenalty = gx.Sum(lx => lx.CalculatePenalty(nowVal))
            })
            .OrderByDescending(rx => rx.SumPenalty)
            .ThenBy(rx => rx.FullName, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    /// <summary>Issues an available copy of a book to a reader if the 3-book limit is not exceeded.</summary>
    public Loan IssueBook(string code, int ticketNum, DateTime nowVal)
    {
        MyRequireNonEmpty(code, "ISBN не може бути порожнім.");

        var volume = LookupVolumeByCode(code.Trim())
            ?? throw new InvalidOperationException($"Книгу з ISBN {code} не знайдено.");
        var member = LookupMemberByTicket(ticketNum)
            ?? throw new InvalidOperationException($"Читача з квитком #{ticketNum} не знайдено.");

        if (TotalActiveRentalsForMember(member.CardNumber) >= MaxActiveRentalsPerMember)
            throw new InvalidOperationException($"Читач #{member.CardNumber} вже має максимум книг ({MaxActiveRentalsPerMember}).");

        if (volume.Copies - TotalActiveRentalsForVolume(volume.Isbn) <= 0)
            throw new InvalidOperationException($"Немає вільних примірників книги \"{volume.Title}\".");

        var nextIdVal = _info.Loans.Count == 0 ? 1 : _info.Loans.Max(lx => lx.Id) + 1;
        var rental = _factoryVal.CreateRental(nextIdVal, volume.Isbn, member.CardNumber, nowVal);

        _info.Loans.Add(rental);
        _store.Save(_info);
        return rental;
    }
    private readonly MyLibraryEntityFactory _factoryVal;

    private Reader? LookupMemberByTicket(int ticketNum) =>
        _info.Readers.FirstOrDefault(rx => rx.CardNumber == ticketNum);

    /// <summary>Returns all readers ordered by card number.</summary>
    public IReadOnlyList<Reader> FetchAllMembers() =>
        _info.Readers.OrderBy(rx => rx.CardNumber).ToList();

    /// <summary>Adds a new book after validating its fields and ISBN uniqueness.</summary>
    public void AddBook(Book volume)
    {
        ArgumentNullException.ThrowIfNull(volume);
        VerifyVolume(volume);

        if (LookupVolumeByCode(volume.Isbn) is not null)
            throw new InvalidOperationException($"Книга з ISBN {volume.Isbn} вже існує.");

        var normalizedVal = _factoryVal.CreateVolume(volume.Isbn, volume.Title, volume.Author, volume.Year, volume.Genre, volume.Copies);
        _info.Books.Add(normalizedVal);
        _store.Save(_info);
    }

    /// <summary>Updates an existing book's details while checking active loan counts.</summary>
    public void UpdateBook(Book volume)
    {
        ArgumentNullException.ThrowIfNull(volume);
        VerifyVolume(volume);

        var existingVal = LookupVolumeByCode(volume.Isbn)
            ?? throw new InvalidOperationException($"Книгу з ISBN {volume.Isbn} не знайдено.");

        var activeRentals = TotalActiveRentalsForVolume(existingVal.Isbn);
        if (volume.Copies < activeRentals)
            throw new InvalidOperationException($"Не можна встановити примірників ({volume.Copies}) менше за видані ({activeRentals}).");

        existingVal.Title = volume.Title.Trim();
        existingVal.Author = volume.Author.Trim();
        existingVal.Year = volume.Year;
        existingVal.Genre = volume.Genre.Trim();
        existingVal.Copies = volume.Copies;
        _store.Save(_info);
    }
    public const int MaxActiveRentalsPerMember = 3;

    private Book? LookupVolumeByCode(string code) =>
        _info.Books.FirstOrDefault(bx => string.Equals(bx.Isbn, code, StringComparison.OrdinalIgnoreCase));

    /// <summary>Finds a book by ISBN or returns null.</summary>
    public Book? FetchVolume(string code) =>
        string.IsNullOrWhiteSpace(code) ? null : LookupVolumeByCode(code.Trim());
}
