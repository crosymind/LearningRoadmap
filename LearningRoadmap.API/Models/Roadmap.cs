using System;
using System.Collections.Generic;

namespace LearningRoadmap.API.Models;

public partial class Roadmap
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? Description { get; set; }

    public string? ThumbnailUrl { get; set; }

    public int CategoryId { get; set; }

    public int CreatedByUserId { get; set; }

    public string Type { get; set; } = null!;

    public string Status { get; set; } = null!;

    public bool IsFeatured { get; set; }

    public int ViewCount { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual User CreatedByUser { get; set; } = null!;

    public virtual ICollection<NodeEdge> NodeEdges { get; set; } = new List<NodeEdge>();

    public virtual ICollection<RoadmapNode> RoadmapNodes { get; set; } = new List<RoadmapNode>();

    public virtual ICollection<UserRoadmap> UserRoadmaps { get; set; } = new List<UserRoadmap>();
}
