using UnityEngine;
using UnityEngine.UI;

public class PlayerBoard : MonoBehaviour
{
    private Image[] FrontCards;
    private Image NextCard;


    private void Start()
    {
        if (FrontCards == null || NextCard == null) { Debug.Log("Board not setted up correclty"); return; }
    }

}
