using System;
using System.Collections.Generic;

namespace LearningRoadmap.API.Models;

public partial class UserProgress
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int NodeId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime UpdatedAt { get; set; }

    public virtual RoadmapNode Node { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
