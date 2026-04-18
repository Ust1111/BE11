using System;
using System.Collections.Generic;

namespace Backend.Entities;

public partial class Task
{
    public int TaskId { get; set; }

    public int? UserId { get; set; }

    public int? CategoryId { get; set; }

    public int? CalendarId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime StartTime { get; set; }

    public int? Duration { get; set; }

    public int? Priority { get; set; }

    public DateTime? Deadline { get; set; }

    public virtual Calendar? Calendar { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<Recommendation> Recommendations { get; set; } = new List<Recommendation>();

    public virtual User? User { get; set; }
}
