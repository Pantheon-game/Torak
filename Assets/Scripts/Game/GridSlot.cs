using System;
using UnityEngine;
using UnityEngine.EventSystems;


public class GridSlot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject parent;
    public GridHandler handler;
    public HandManager handManager;
    public GameObject base_card;
    public GameObject top_card;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (GlobalManager.selected_card == null || top_card != null)
        {
            return;
        }

        if (base_card == null)
        {
            Transform card = GlobalManager.selected_card.transform;
            card.SetParent(parent.transform);
            card.localPosition = new Vector3(0, 0, 0);
            card.localRotation = Quaternion.LookRotation(Vector3.up, Vector3.right);
            handManager.ReleaseCard(GlobalManager.selected_card);
            base_card = GlobalManager.selected_card;
            GlobalManager.selected_card = null;
        }
        else
        {
            if (canKill())
            {
                killCard();
            }
            else //show you can't do that
            {
                // todo: add shit here
            }
        }
    }

    public bool canKill()
    {
        CardData base_data = base_card.GetComponent<CardData>();
        CardData top_data = GlobalManager.selected_card.GetComponent<CardData>();

        if ((top_data.suit == GlobalManager.trump && base_data.suit != GlobalManager.trump) 
            || (base_data.suit == top_data.suit && GlobalManager.getStenght(top_data.strength) > GlobalManager.getStenght(base_data.strength)))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void hoverCard(bool isBase)
    {
        Transform card = GlobalManager.selected_card.transform;
        card.SetParent(parent.transform);
        if (isBase) {card.localPosition = new Vector3(0, 0, 0);}
        else {card.localPosition = new Vector3(-0.025f, 0.0001f, 0);}
        card.localRotation = Quaternion.LookRotation(Vector3.up, Vector3.right);
        handManager.ReleaseCard(GlobalManager.selected_card);
    }

    private void killCard() //Top card stronger, kills bottom card
    {
        top_card = GlobalManager.selected_card;
        Transform card = GlobalManager.selected_card.transform;
        card.SetParent(parent.transform);
        card.localPosition = new Vector3(0, 0.0001f, 0);
        card.localRotation = Quaternion.LookRotation(Vector3.up, Vector3.right);
        handManager.ReleaseCard(GlobalManager.selected_card);
        GlobalManager.selected_card = null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (base_card != null && GlobalManager.selected_card != null && canKill() && top_card == null)
        {
            hoverCard(false);
        }
        else if (!handler.hasCardsPlaced() && GlobalManager.selected_card != null)
        {
            hoverCard(true);
        }
        else if (GlobalManager.selected_card != null && base_card == null)
        {
            hoverCard(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        
    }
}