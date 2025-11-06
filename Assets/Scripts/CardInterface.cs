using System;
using UnityEngine;

public abstract class CardInterface
{
    private PlayerHolderEnum _myOwner;
    public virtual void CardEffect() { Debug.Log("Card Has no effect"); }
    public void ApplyCardEffect() { CardEffect(); }

    public void PlayerHolder(bool isPlayer1)
    {
        _myOwner = isPlayer1 ? PlayerHolderEnum.Player1 : global::PlayerHolderEnum.Player2;
    }
}
