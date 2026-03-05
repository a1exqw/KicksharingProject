using System;
using System.Collections.Generic;

namespace KicksharingProject.Models;

public partial class PaymentStatus
{
    public int Id { get; set; }

    public string StatusName { get; set; } = null!;

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
