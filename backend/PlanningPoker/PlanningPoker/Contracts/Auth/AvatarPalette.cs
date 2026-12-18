namespace PlanningPoker.Contracts.Auth;

public static class AvatarPalette
{
    public static readonly HashSet<string> AllowedColors = new(StringComparer.OrdinalIgnoreCase)
    {
        "#1E7656",
        "#315EA8",
        "#6941A5",
        "#A34C73",
        "#8B5D24",
        "#475569"
    };

    public static bool IsValid(string color)
    {
        return !string.IsNullOrWhiteSpace(color) && AllowedColors.Contains(color);
    }
}