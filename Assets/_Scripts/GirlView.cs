// Game/Views/GirlView.cs
using System.Collections.Generic;
using UnityEngine;

public class GirlView : MonoBehaviour
{
    // Словарь точек крепления. На девушке в сцене должны быть пустые объекты-дети: 
    // HairPoint, DressPoint, ShoesPoint и т.д., расположенные там, где должна быть одежда.
    private readonly Dictionary<string, Transform> _anchorPoints = new();

    // Чтобы поверх старой одежды не накладывалась новая полупрозрачная текстура
    private readonly Dictionary<string, SpriteRenderer> _wornRenderers = new();

    private void Awake()
    {
        foreach (Transform child in transform)
        {
            if (child.name.EndsWith("Point"))
            {
                _anchorPoints[child.name.Replace("Point", "")] = child;
            }
        }
    }

    public void Dress(ClothingItemSO item)
    {
        if (!_anchorPoints.TryGetValue(item.bodyAnchorPoint, out var anchor)) return;

        // Удаляем старый рендерер, если он был создан скриптом
        if (_wornRenderers.TryGetValue(item.bodyAnchorPoint, out var oldRenderer))
        {
            Destroy(oldRenderer.gameObject);
        }

        var go = new GameObject($"{item.itemName}_Renderer");
        go.transform.SetParent(anchor);
        go.transform.localPosition = Vector3.zero;

        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = item.sprite;
        renderer.sortingOrder = GetSortingOrderForAnchor(item.bodyAnchorPoint); // Порядок слоев

        _wornRenderers[item.bodyAnchorPoint] = renderer;
    }

    public void Undress(string anchorPoint)
    {
        if (_wornRenderers.TryGetValue(anchorPoint, out var renderer))
        {
            Destroy(renderer.gameObject);
            _wornRenderers.Remove(anchorPoint);
        }
    }

    private int GetSortingOrderForAnchor(string anchor)
    {
        // Пример: обувь должна быть под платьем, а волосы — самым верхним слоем
        return anchor switch
        {
            "Shoes" => 0,
            "Dress" => 1,
            "Necklace" => 2,
            "Eyebrows" => 98,
            "Lipstick" => 99,
            "Hair" => 100,
            _ => 50
        };
    }
}