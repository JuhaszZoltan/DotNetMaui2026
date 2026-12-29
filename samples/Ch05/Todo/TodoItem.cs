namespace Todo;

// A modell. Az IsDone értékét csak a jelölőnégyzet írja, ezért nem kell értesítenie a felületet.
public class TodoItem
{
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }
}
