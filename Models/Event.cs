using System;
using System.Collections.Generic;

namespace Graduation.Models;

public partial class Event
{
    public int EventId { get; set; }

    public string Title { get; set; } = null!;

    public DateOnly Date { get; set; }

    public string? Description { get; set; }

    public string OrganizerName { get; set; } = null!;

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
