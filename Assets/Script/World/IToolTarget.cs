// Anything in the world that reacts to a tool (trees, rocks, ore, farm tiles, the pond).
public interface IToolTarget
{
    // True if this tool does something here (used to pick the target in front of the player).
    bool Accepts(ItemData tool);

    // Called at the moment the tool swing lands.
    void OnTool(ItemData tool, ToolUser user);
}
