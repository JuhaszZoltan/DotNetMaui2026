namespace Trails;

// A szerver 400-as válaszának törzse: mezőnként a hibaüzenetek.
public class ValidationProblem
{
    public Dictionary<string, string[]> Errors { get; set; } = new();
}
