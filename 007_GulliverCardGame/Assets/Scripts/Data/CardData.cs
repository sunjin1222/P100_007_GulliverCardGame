public enum CardColor
{
    None,
    Red,
    Blue,
    Green,
    Yellow,
    Purple
}

public enum CardType
{
    Normal,
    Gulliver,
    Lilliput,
    Brobdingnag
}

public class CardData
{
    public CardType Type { get; }
    public CardColor Color { get; }
    public int Number { get; }

    public CardData(CardColor color, int number)
    {
        Type = CardType.Normal;
        Color = color;
        Number = number;
    }

    public CardData(CardType type)
    {
        Type = type;
        Color = CardColor.None;

        Number = type == CardType.Lilliput ? 0 : 13;
    }
}