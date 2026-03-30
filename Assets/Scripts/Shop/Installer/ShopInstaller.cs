using UnityEngine;
using Zenject;

namespace Project.Shop
{
    public class ShopInstaller : MonoInstaller
    {
        [SerializeField] private ShopItem _shopItem;
        [SerializeField] private BuyButton _buyButton;
        [SerializeField] private GameShop shop;

        [SerializeField] private Transform _shopItemHolder;
        [SerializeField] private ShopItemPopup _shopItemPopup;

        public override void InstallBindings()
        {
            Container.Bind<ShopItemPopup>().FromInstance(_shopItemPopup).AsSingle();
            Container.Bind<GameShop>().FromInstance(shop).AsSingle();
            Container.BindFactory<ShopItemData, ShopItem, ShopItem.Factory>().FromComponentInNewPrefab(_shopItem)
                .UnderTransform(_shopItemHolder);
        }
    }
}