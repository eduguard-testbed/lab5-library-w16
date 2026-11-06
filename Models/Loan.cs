namespace Library.Models;

public class Loan
{
    public const int DefaultRentalDayCount = 14;
    public int CardNumber { get; set; }

    public bool IsGivenBack => ReturnedAt.HasValue;
    public DateTime DueAt { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string Isbn { get; set; } = "";
    public const decimal DailyPenaltyAmount = 5m;

    /// <summary>
    /// Returns a short formatted description of the loan.
    /// </summary>
    public override string ToString()
    {
        var statusVal = ReturnedAt.HasValue
            ? $"повернено {ReturnedAt.Value:yyyy-MM-dd}"
            : $"на руках до {DueAt:yyyy-MM-dd}";
        return $"Видача #{Id}: ISBN {Isbn}, квиток #{CardNumber}, видано {IssuedAt:yyyy-MM-dd}, {statusVal}";
    }

    public int Id { get; set; }

    /// <summary>
    /// Calculates the overdue fine in UAH for the specified date.
    /// </summary>
    public decimal CalculatePenalty(DateTime nowVal)
    {
        var verifyMoment = ReturnedAt ?? nowVal;
        if (verifyMoment.Date <= DueAt.Date)
        {
            return 0m;
        }

        var lateDayCount = (verifyMoment.Date - DueAt.Date).Days;
        return lateDayCount * DailyPenaltyAmount;
    }

    /// <summary>
    /// Checks whether the loan is overdue at the specified date.
    /// </summary>
    public bool IsLate(DateTime nowVal)
    {
        var verifyMoment = ReturnedAt ?? nowVal;
        return verifyMoment.Date > DueAt.Date;
    }
}
