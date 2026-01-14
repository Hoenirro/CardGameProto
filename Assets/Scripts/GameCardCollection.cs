using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "CardCollection", menuName = "ScriptableObjects/CardCollection", order = 1)]
public class GameCardCollection : ScriptableObject
{
    private GameObject cardGO;
    [SerializeField] private Sprite[] cardsSprites;
    public string[] RandomDeckDraw(int k)
    {
        string[] cardsDraw = { };
        for (int i = 0; i > k; i++) 
        { 
            int cardNumber = Random.Range(0, cardsSprites.Length);
        }

        return cardsDraw;
    }

    public GameObject CardEnsambler(string cardName) { 
        GameObject Card = new GameObject();
        return Card;
    }
}
