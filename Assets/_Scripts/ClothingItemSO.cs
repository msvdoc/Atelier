
// Game/Models/ClothingItemSO.cs
using UnityEngine;



[CreateAssetMenu(fileName = "NewClothingItem", menuName = "Game/Clothing Item")]
public class ClothingItemSO : ScriptableObject
{
    public string itemName;
    public ClothingCategory category;

    // Ссылка на префаб или спрайт. Для простоты будем использовать SpriteRenderer на теле.
    [Header("Visuals")]
    public Sprite sprite;

    // Точка крепления на теле девушки (например, "Hair", "Dress")
    public string bodyAnchorPoint;
}