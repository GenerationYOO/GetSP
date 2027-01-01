using PlanningPoker.Models;

namespace PlanningPoker.Services;

public static class CardDecks
{
    public static readonly Dictionary<DeckType, decimal[]> NumericDecks = new()
    {
        [DeckType.Fibonacci] = new[] { 0m, 1m, 2m, 3m, 5m, 8m, 13m, 21m, 34m, 55m, 89m },
        [DeckType.ModifiedFibonacci] = new[] { 0.5m, 1m, 2m, 3m, 5m, 8m, 13m, 21m, 34m, 55m, 89m },
        [DeckType.PowersOfTwo] = new[] { 0m, 1m, 2m, 4m, 8m, 16m, 32m, 64m }
    };

    public static readonly Dictionary<DeckType, string[]> StringDecks = new()
    {
        [DeckType.TShirt] = new[] { "XS", "S", "M", "L", "XL", "XXL" }
    };

    public static bool IsNumericDeck(DeckType deckType) => NumericDecks.ContainsKey(deckType);
    public static bool IsStringDeck(DeckType deckType) => StringDecks.ContainsKey(deckType);

    public static bool IsValidNumeric(DeckType deckType, decimal? value)
    {
        if (!value.HasValue) return false;
        return NumericDecks.TryGetValue(deckType, out var deck) && deck.Contains(value.Value);
    }

    public static bool IsValidString(DeckType deckType, string? value)
    {
        if (string.IsNullOrEmpty(value)) return false;
        return StringDecks.TryGetValue(deckType, out var deck) && deck.Contains(value);
    }
}