using System;
using System.Collections.Generic;

namespace AvaloniaPracticeZheltov11112026.Models;

public partial class Project
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Customer { get; set; } = null!;

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
