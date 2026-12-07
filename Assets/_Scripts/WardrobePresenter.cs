using System.Collections.Generic;
using UnityEngine;

public class WardrobePresenter : MonoBehaviour
{
    // Ссылки на View (заполняются через Inspector или Dependency Injection)
    [SerializeField] private WardrobeUIView _view;
    [SerializeField] private GirlView _girlView;
    
    private Dictionary<ClothingCategory, ClothingItemSO> _currentOutfit = new();
    private List<ClothingItemSO> _allItems;



    private void Start()
    {
        LoadAllClothingItems(); // Загрузка всех SO из Resources или Addressables
        _view.Initialize(this);
        //UpdateBottomPanel(ClothingCategory.Dress); // Показываем платья по умолчанию
    }


    private void LoadAllClothingItems()
    {
        // Самый простой способ загрузки всех ассетов одной кнопкой
        _allItems = new List<ClothingItemSO>(Resources.LoadAll<ClothingItemSO>("Clothes"));
    }


    // Вызывается из View при клике на категорию сверху
    public void OnCategorySelected(ClothingCategory category)
    {
        var itemsOfCategory = _allItems.FindAll(item => item.category == category);
        _view.UpdateBottomPanel(itemsOfCategory);
    }


    // Вызывается из View при клике на конкретную вещь снизу
    public void OnClothingItemClicked(ClothingItemSO item)
    {
        // Если вещь уже надета, просто снимаем её (устанавливаем null)
        if (_currentOutfit.ContainsKey(item.category) && _currentOutfit[item.category] == item)
        {
            _currentOutfit.Remove(item.category);
            _girlView.Undress(item.bodyAnchorPoint);
        }
        else
        {
            // Снимаем старую вещь этой категории, если она была
            if (_currentOutfit.ContainsKey(item.category))
            {
                var oldItem = _currentOutfit[item.category];
                _girlView.Undress(oldItem.bodyAnchorPoint);
            }

            // Одеваем новую
            _currentOutfit[item.category] = item;
            _girlView.Dress(item);
        }
    }
}
