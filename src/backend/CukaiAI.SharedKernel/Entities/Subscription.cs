using System.ComponentModel.DataAnnotations.Schema;
using CukaiAI.SharedKernel.Enums;

namespace CukaiAI.SharedKernel.Entities;

public class Subscription : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public SubscriptionTier Tier { get; set; } = SubscriptionTier.Free;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    [NotMapped]
    public bool IsActive => EndDate == null || EndDate > DateTime.UtcNow;
}
