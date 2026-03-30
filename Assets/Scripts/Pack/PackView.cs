using System;
using Project.CardSystem;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace Project.PackSystem
{
    public class PackView : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
    {
        [SerializeField] private Image _image;
        [SerializeField] private TextMeshProUGUI _countText;
        [Inject] private IGameInput _gameInput;

        private Vector3 _startPos=new Vector3();

        private int _packID=0;

        public event Action<int> OnStartDrag;
        public event Action<int> OnDragEnd;

        [Inject]
        public void Constructor(PackData data)
        {
            SetData(data);
        }

        private void SetData(PackData packData)
        {
            _image.sprite = packData.Sprite;
            _packID = packData.ItemID;
        }

        public void UpdateCount(int count)
        {
            _countText.text = count.ToString();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _startPos = transform.localPosition;
            _image.maskable = false;
            OnStartDrag?.Invoke(_packID);
        }

        public void OnDrag(PointerEventData eventData)
        {
            transform.position = _gameInput.MousePosition;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _image.maskable = false;
            transform.localPosition = _startPos;
            OnDragEnd?.Invoke(-1);
        }


        public class Factory : PlaceholderFactory<PackData, PackView>
        {
        }
    }
}