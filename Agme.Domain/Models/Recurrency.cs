// Models/Recurrency.cs
namespace Agme.Domain.Models;

public class Recurrency
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<RecurringPayment> RecurringPayments { get; set; } = new List<RecurringPayment>();
}