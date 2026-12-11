// Models/UrgencyLevel.cs

namespace Agme.Domain.Models;

public class UrgencyLevel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<RecurringPayment> RecurringPayments { get; set; } = new List<RecurringPayment>();
}