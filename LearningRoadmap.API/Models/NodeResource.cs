using System;
using System.Collections.Generic;

namespace LearningRoadmap.API.Models;

public partial class NodeResource
{
    public int Id { get; set; }

    public int NodeId { get; set; }

    public string Title { get; set; } = null!;

    public string Url { get; set; } = null!;

    public string ResourceType { get; set; } = null!;

    public int SortOrder { get; set; }

    public int UpvoteCount { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Bookmark> Bookmarks { get; set; } = new List<Bookmark>();

    public virtual RoadmapNode Node { get; set; } = null!;
}
