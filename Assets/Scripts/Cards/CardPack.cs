using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardPack : MonoBehaviour
{
    [SerializeField] private GameObject cardPrefab;
    private List<GameObject> cardList;
    void Start()
    {
        for (int i = 0; i < GlobalManager.suits.Length; i ++)
        {
            for (int a = 0; a < GlobalManager.ranks.Length; a++)
            {
                GameObject card = Instantiate(cardPrefab);
                CardData cardData = card.GetComponent<CardData>();
                cardData.suit = GlobalManager.suits[i];
                cardData.strength = GlobalManager.ranks[i];
                cardList.Add(card);
            }
        }
        cardList = cardList.OrderBy( x => Random.value ).ToList();
    }

    void Update()
    {
        
    }
}
