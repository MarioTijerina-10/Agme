// Models/Provider.cs

namespace Agme.Domain.Models;

public class Provider
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public int FkCategory { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<RecurringPayment> RecurringPayments { get; set; } = new List<RecurringPayment>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<ScheduledPayment> ScheduledPayments { get; set; } = new List<ScheduledPayment>();
}