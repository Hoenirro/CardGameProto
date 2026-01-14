using UnityEngine;

[CreateAssetMenu(fileName = "Card", menuName = "ScriptableObjects/Card", order = 2)]

public class CardScriptable : ScriptableObject
{
    [SerializeField] private Sprite _sprite;
    [SerializeField] private string _cardName;
    [SerializeField] private CardEffect _cardEffect;
    [SerializeField] private int _str = 0;
    [SerializeField] private int _def = 0;
}
