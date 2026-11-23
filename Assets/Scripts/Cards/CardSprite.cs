using System;
using System.Linq;
using UnityEngine;

public class CardSprite : MonoBehaviour
{
    private CardData data;
    private bool rendered = false;
    [SerializeField] private Renderer cardRenderer;
    [SerializeField] private const int frontMaterialIndex = 0;

    void Start()
    {
        data = GetComponent<CardData>();
        if (!string.IsNullOrEmpty(data.suit))
        {
            UpdateMat();
        }
    }
    
    void Update()
    {
        if (!rendered && !string.IsNullOrEmpty(data.suit))
        {
            UpdateMat();
        }
    }

    void UpdateMat()
    {
        var mat = cardRenderer.materials[frontMaterialIndex];
        mat.SetTexture("_BaseTex", Resources.Load<Texture2D>($"Card fronts/{data.front}"));
        mat.SetTexture("_TopTex",  Resources.Load<Texture2D>($"Card tops/{data.suit_type}/{data.strength}-{data.suit}"));
        rendered = true;
    }
}
