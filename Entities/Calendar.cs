using System;
using System.Collections.Generic;

namespace Backend.Entities;

public partial class Calendar
{
    public int CalendarId { get; set; }

    public int? UserId { get; set; }

    public int? StartWeekDay { get; set; }

    public int? WorkingHours { get; set; }

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();

    public virtual User? User { get; set; }
}
