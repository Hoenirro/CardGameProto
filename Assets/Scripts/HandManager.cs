using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    private bool _isPlayerHand = false;

    public bool IsPlayerHand
    {
        get => _isPlayerHand;
        set
        {
            _isPlayerHand = value;
        }
    }

    public void PlaceCard(GameObject card)
    {
        card.transform.SetParent(this.transform, false);
    }

}
