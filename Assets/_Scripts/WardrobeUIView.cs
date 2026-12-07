// Game/Views/WardrobeUIView.cs
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WardrobeUIView : MonoBehaviour, IWardrobeView
{
    [SerializeField] private Button[] _categoryButtons; // Перетащите сюда кнопки Причёска, Платье и т.д.
    [SerializeField] private Transform _bottomPanelContent; // Контейнер внутри ScrollRect внизу экрана
    [SerializeField] private GameObject _clothingButtonPrefab; // Префаб кнопки с картинкой вещи

    private WardrobePresenter _presenter;


    public void Initialize(WardrobePresenter presenter)
    {
        _presenter = presenter;
        
        for (int i = 0; i < _categoryButtons.Length; i++)
        {
            int index = i; // Захват переменной для лямбды
            _categoryButtons[i].onClick.AddListener(() => _presenter.OnCategorySelected((ClothingCategory)index));
        }
    }


    public void UpdateBottomPanel(List<ClothingItemSO> items)
    {
        // Очищаем старые кнопки
        foreach (Transform child in _bottomPanelContent) Destroy(child.gameObject);

        foreach (var item in items)
        {
            var buttonGo = Instantiate(_clothingButtonPrefab, _bottomPanelContent);
            var btn = buttonGo.GetComponent<Button>();

            var image = buttonGo.GetComponent<Image>();
            if (image != null && item.sprite != null) image.sprite = item.sprite;

            // Передаем ссылку на сам SO в замыкание
            var capturedItem = item;
            btn.onClick.AddListener(() => _presenter.OnClothingItemClicked(capturedItem));
        }
    }
}