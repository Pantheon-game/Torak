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
        if (GlobalManager.selected_card != parent)
        {
            anim_controller.SetTrigger("Hover");
        }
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
            anim_controller.SetTrigger("UnHover");
            if (GlobalManager.gridHandler.hasCardsPlaced())
            {
                for (int i = 0; i < GlobalManager.gridHandler.width; i++)
                {
                    for (int a = 0; a < GlobalManager.gridHandler.height; a++)
                    {
                        // These will track the player turn as well in the future
                        if (GlobalManager.gridHandler.grid[i][a].script.base_card != null && GlobalManager.gridHandler.grid[i][a].script.canKill())
                        {
                            GlobalManager.gridHandler.grid[i][a].script.hoverCard(false);
                            return;
                        }
                        else if (GlobalManager.gridHandler.grid[i][a].script.base_card == null)
                        {
                            GlobalManager.gridHandler.grid[i][a].script.hoverCard(true);
                            return;
                        }
                    }
                }
            }
            else
            {
                GlobalManager.gridHandler.grid[0][0].script.hoverCard(true);
            }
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
