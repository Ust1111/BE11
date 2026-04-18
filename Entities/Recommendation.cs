using System;
using System.Collections.Generic;

namespace Backend.Entities;

public partial class Recommendation
{
    public int RecId { get; set; }

    public int? UserId { get; set; }

    public int? TaskId { get; set; }

    public string? Text { get; set; }

    public string? Status { get; set; }

    public virtual Task? Task { get; set; }

    public virtual User? User { get; set; }
}
