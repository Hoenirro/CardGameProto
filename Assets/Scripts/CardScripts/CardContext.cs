using UnityEngine;

public enum CardOwner
{
    Player,
    Opponent,
}
public enum CardPlace
{
    Hand,
    Deck,
    DiscardPile,
    NextSlot,
    Frontline,
}

public class CardContext
{
    private CardOwner _owner;
    private CardPlace _location;

    public CardContext(CardOwner owner, CardPlace location)
    {
        _owner = owner;
        _location = location;
    }
}


