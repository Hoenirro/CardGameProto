using System;
using UnityEngine;

public abstract class CardEffect : ScriptableObject
{
    public abstract void Execute(CardContext context);
}

[CreateAssetMenu(menuName = "CardEffects/Attack")]
public class AttackEffect : CardEffect
{
    public override void Execute(CardContext context)
    {
        Debug.Log("Executing Attack Effect");
    }
}
