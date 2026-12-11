// Models/RecurringPayment.cs

namespace Agme.Domain.Models;

public class RecurringPayment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // En el diagrama es Double. Para montos monetarios se recomienda decimal.
    public double Amount { get; set; }

    public bool IsEnabled { get; set; }
    public bool IsActive { get; set; }
    public DateTime? DeletionDate { get; set; }
    public string? Notes { get; set; }

    public int UrgencyLevelId { get; set; }
    public UrgencyLevel UrgencyLevel { get; set; } = null!;

    public int FkRecurrency { get; set; }
    public Recurrency Recurrency { get; set; } = null!;

    public int FkProvider { get; set; }
    public Provider Provider { get; set; } = null!;

    public int FkCategory { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}