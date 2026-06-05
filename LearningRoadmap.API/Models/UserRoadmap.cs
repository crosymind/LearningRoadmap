using System;
using System.Collections.Generic;

namespace LearningRoadmap.API.Models;

public partial class UserRoadmap
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int RoadmapId { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual Roadmap Roadmap { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
