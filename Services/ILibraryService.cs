using Library.Models;

namespace Library.Services;

public interface ILibraryService
{
    /// <summary>Adds a new book to the library catalog.</summary>
    void AddBook(Book volume);

    /// <summary>Updates an existing book in the library catalog.</summary>
    void UpdateBook(Book volume);

    /// <summary>Removes a book by ISBN if it has no active loans.</summary>
    void RemoveBook(string code);

    /// <summary>Registers a new reader.</summary>
    void AddReader(Reader member);

    /// <summary>Updates an existing reader's information.</summary>
    void UpdateReader(Reader member);

    /// <summary>Removes a reader by card number if they have no unreturned books.</summary>
    void RemoveReader(int ticketNum);

    /// <summary>Issues a book copy to a reader for 14 days.</summary>
    Loan IssueBook(string code, int ticketNum, DateTime nowVal);

    /// <summary>Marks a loan as returned and returns the overdue fine in UAH.</summary>
    decimal ReturnBook(int rentalId, DateTime nowVal);

    /// <summary>Searches books by text, year, and genre, and sorts the result.</summary>
    IReadOnlyList<Book> SearchBooks(string? textVal, int? yr, string? category, string orderBy);

    /// <summary>Returns all books in the catalog.</summary>
    IReadOnlyList<Book> FetchAllVolumes();

    /// <summary>Finds a book by ISBN or returns null.</summary>
    Book? FetchVolume(string code);

    /// <summary>Returns the number of currently available copies for the given ISBN.</summary>
    int FetchAvailableCopies(string code);

    /// <summary>Returns all registered readers.</summary>
    IReadOnlyList<Reader> FetchAllMembers();

    /// <summary>Finds a reader by card number or returns null.</summary>
    Reader? FetchMember(int ticketNum);

    /// <summary>Returns all active (unreturned) loans.</summary>
    IReadOnlyList<Loan> FetchActiveRentals();

    /// <summary>Returns the top most popular books by total loan count.</summary>
    IReadOnlyList<PopularVolumeStat> FetchTopPopularVolumes(int total);

    /// <summary>Returns readers who currently have overdue books and their total fine.</summary>
    IReadOnlyList<LateMemberStat> FetchLateMembers(DateTime nowVal);

    /// <summary>Returns the average loan duration in days for returned books.</summary>
    double FetchAverageRentalDurationDayCount();

    /// <summary>Returns the number of loans issued in each month of the specified year.</summary>
    IReadOnlyList<MonthlyRentalStat> FetchMonthlyRentalCounts(int yr);
}
