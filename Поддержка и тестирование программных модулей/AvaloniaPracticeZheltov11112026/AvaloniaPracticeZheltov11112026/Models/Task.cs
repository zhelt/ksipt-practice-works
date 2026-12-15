using System;
using System.Collections.Generic;

namespace AvaloniaPracticeZheltov11112026.Models;

public partial class Task
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    public string Title { get; set; } = null!;

    public decimal Hours { get; set; }

    public decimal HourRate { get; set; }

    public virtual Project Project { get; set; } = null!;
}
