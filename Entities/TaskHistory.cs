using System;
using System.Collections.Generic;

namespace Backend.Entities;

public partial class TaskHistory
{
    public int HistoryId { get; set; }

    public int TaskId { get; set; }

    public int UserId { get; set; }

    public int? ActualDuration { get; set; }

    public bool? Completed { get; set; }

    public DateTime? CompletionTime { get; set; }
}
