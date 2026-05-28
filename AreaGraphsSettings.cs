using ExileCore2.Shared.Interfaces;
using ExileCore2.Shared.Nodes;

namespace AreaGraphs;

public class AreaGraphsSettings : ISettings
{
    public ToggleNode Enable { get; set; } = new ToggleNode(false);
    public ToggleNode ShowOnlyCurrentRoom { get; set; } = new ToggleNode(false);
    public ToggleNode ShowAllNames { get; set; } = new ToggleNode(false);
    public RangeNode<int> LineThickness { get; set; } = new RangeNode<int>(2, 1, 10);
}
