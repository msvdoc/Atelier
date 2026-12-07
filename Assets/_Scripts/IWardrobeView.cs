// Game/Views/IWardrobeView.cs
using System.Collections.Generic;

public interface IWardrobeView
{
    void Initialize(WardrobePresenter presenter);
    void UpdateBottomPanel(List<ClothingItemSO> items);
}
