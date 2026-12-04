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
        if (GlobalManager.selected_card != null)
        {
            Transform card = GlobalManager.selected_card.transform;
            card.SetParent(parent.transform);
            card.localPosition = Vector3.zero;
            card.localRotation = Quaternion.LookRotation(Vector3.up, Vector3.right);
            handManager.ReleaseCard(GlobalManager.selected_card);
            GlobalManager.selected_card = null;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        
    }
}