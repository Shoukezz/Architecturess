using System;

namespace Domain.ValueObjects;

public class LoanPeriod
{
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }

    private LoanPeriod(DateTime startDate, DateTime endDate)
    {
        StartDate = startDate;
        EndDate = endDate;
    }

    public static LoanPeriod Create(DateTime startDate, int durationInDays = 14)
    {
        if (durationInDays <= 0)
            throw new ArgumentException("Loan duration must be positive");

        var endDate = startDate.AddDays(durationInDays);
        return new LoanPeriod(startDate, endDate);
    }

    public static LoanPeriod CreateWithEndDate(DateTime startDate, DateTime endDate)
    {
        if (endDate <= startDate)
            throw new ArgumentException("End date must be after start date");

        return new LoanPeriod(startDate, endDate);
    }

    public bool IsOverdue(DateTime currentDate) => currentDate > EndDate;

    public int DaysOverdue(DateTime currentDate)
    {
        if (!IsOverdue(currentDate))
            return 0;
        
        return (currentDate - EndDate).Days;
    }

    public int DurationInDays => (EndDate - StartDate).Days;
}
