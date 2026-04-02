using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Project.CardSystem;
using UnityEngine;
using Zenject;

namespace Project.PackSystem
{
    public class PackController : IInitializable, IDisposable
    {
        private PackCatalog _catalog;
        private IInventory _inventory;
        private InventoryData _catalogData;

        private PackView.Factory _factory;

        private readonly Dictionary<int, PackView> _packs = new();

        private int _currentPackID = -1;

        [Inject]
        public void Construct(IInventory inventory, PackView.Factory factory, PackCatalog packCatalog)
        {
            _inventory = inventory;
            _factory = factory;
            _catalog = packCatalog;
        }

        public async void Initialize()
        {
            await LoadCatalog();
        }

        private async UniTask LoadCatalog()
        {
            await Awaitable.EndOfFrameAsync();
            _catalogData = _inventory.GetAllItem(ItemDataType.Pack);
            _catalogData.OnItemChange += UpdateItem;

            UpdateItem();
        }

        public void CreatePack(int id, int count)
        {
            var data = _catalog.GetItem(id);
            var pack = _factory.Create(data);

            _packs.Add(id, pack);

            pack.OnStartDrag += SetCurrentID;
            pack.OnDragEnd += SetCurrentID;
        }

        private void SetCurrentID(int id)
        {
            _currentPackID = id;
        }

        private void UpdateItem()
        {
            foreach (var item in _catalogData.Catalog) UpdatePack(item.ID, item.Count);
        }

        private void UpdatePack(int id, int count)
        {
            if (!_packs.TryGetValue(id, out var pack))
            {
                CreatePack(id, count);
                pack = _packs[id];
            }

            pack.UpdateCount(count);

            pack.gameObject.SetActive(count > 0);
        }

        public PackData GetCurrentPack()
        {
            if (_currentPackID == -1)
            {
                return null;
            }
            var data = _catalog.GetItem(_currentPackID);
            _inventory.TryRemoveItem(data);
            return data;
        }

        public void Dispose()
        {
            foreach (var pack in _packs.Values)
            {
                pack.OnStartDrag -= SetCurrentID;
                pack.OnDragEnd -= SetCurrentID;                
            }

            _catalogData.OnItemChange -= UpdateItem;
        }
    }
}