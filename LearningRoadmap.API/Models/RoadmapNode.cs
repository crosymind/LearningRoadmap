using System;
using System.Collections.Generic;

namespace LearningRoadmap.API.Models;

public partial class RoadmapNode
{
    public int Id { get; set; }

    public int RoadmapId { get; set; }

    public int? ParentNodeId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string NodeType { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int SortOrder { get; set; }

    public int PositionX { get; set; }

    public int PositionY { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<RoadmapNode> InverseParentNode { get; set; } = new List<RoadmapNode>();

    public virtual ICollection<NodeEdge> NodeEdgeSourceNodes { get; set; } = new List<NodeEdge>();

    public virtual ICollection<NodeEdge> NodeEdgeTargetNodes { get; set; } = new List<NodeEdge>();

    public virtual ICollection<NodeResource> NodeResources { get; set; } = new List<NodeResource>();

    public virtual RoadmapNode? ParentNode { get; set; }

    public virtual Roadmap Roadmap { get; set; } = null!;

    public virtual ICollection<UserProgress> UserProgresses { get; set; } = new List<UserProgress>();
}
