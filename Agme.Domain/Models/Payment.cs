// Models/Payment.cs

namespace Agme.Domain.Models;

public class Payment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // En el diagrama es Double. Para montos monetarios se recomienda decimal.
    public double Amount { get; set; }

    public bool IsSinglePayment { get; set; }
    public bool IsActive { get; set; }
    public DateTime? DeletionDate { get; set; }
    public DateTime PaymentDate { get; set; }

    public int? FkRecurringPayment { get; set; }
    public RecurringPayment? RecurringPayment { get; set; }

    public int? FkScheduledPayment { get; set; }
    public ScheduledPayment? ScheduledPayment { get; set; }

    public int FkProvider { get; set; }
    public Provider Provider { get; set; } = null!;

    public int FkCategory { get; set; }
    public Category Category { get; set; } = null!;
}