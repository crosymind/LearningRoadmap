using System;
using System.Collections.Generic;

namespace LearningRoadmap.API.Models;

public partial class NodeEdge
{
    public int Id { get; set; }

    public int RoadmapId { get; set; }

    public int SourceNodeId { get; set; }

    public int TargetNodeId { get; set; }

    public string EdgeType { get; set; } = null!;

    public virtual Roadmap Roadmap { get; set; } = null!;

    public virtual RoadmapNode SourceNode { get; set; } = null!;

    public virtual RoadmapNode TargetNode { get; set; } = null!;
}
