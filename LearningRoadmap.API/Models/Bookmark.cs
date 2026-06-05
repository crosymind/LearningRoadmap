using System;
using System.Collections.Generic;

namespace LearningRoadmap.API.Models;

public partial class Bookmark
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ResourceId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual NodeResource Resource { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
