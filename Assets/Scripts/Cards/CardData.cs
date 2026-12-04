using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardData : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private Animator anim_controller;
    [SerializeField] private GameObject parent;
    public string suit;
    public string suit_type = "Basic";
    public string strength;
    public string front = "Basic";
    

    public void OnPointerEnter(PointerEventData eventData)
    {
        anim_controller.SetTrigger("Hover");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (GlobalManager.selected_card != parent)
        {
            anim_controller.SetTrigger("UnHover");
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (GlobalManager.selected_card == null)
        {
            GlobalManager.selected_card = parent;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim_controller = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
