// Models/ScheduledPayment.cs

namespace Agme.Domain.Models;

public class ScheduledPayment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // En el diagrama es Int. Considera decimal si maneja centavos.
    public double Amount { get; set; }

    public DateTime PaymentDate { get; set; }
    public bool IsActive { get; set; }
    public DateTime? DeletionDate { get; set; }
    public string? Notes { get; set; }

    public int FkProvider { get; set; }
    public Provider Provider { get; set; } = null!;

    public int FkCategory { get; set; }
    public Category Category { get; set; } = null!;

    public int FkUser { get; set; }

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}