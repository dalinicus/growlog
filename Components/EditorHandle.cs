namespace grow_log.Components;

// Lets the timeline header's Save button trigger the editor shown in the entry body.
public sealed class EditorHandle
{
    public Func<Task>? Save { get; set; }
}
