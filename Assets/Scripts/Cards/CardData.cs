using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardData : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] public Animator anim_controller;
    public string suit;
    public string suit_type = "Basic";
    public string strength;
    public string front = "Basic";

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("pointer enter");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("pointer exit");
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
