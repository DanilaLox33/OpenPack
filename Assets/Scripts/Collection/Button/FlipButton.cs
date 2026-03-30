using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Project.CardCollection
{
    public class FlipButton : MonoBehaviour
    {
        private CollectionController _controller;
        [SerializeField] private Button _button;
        [SerializeField] private bool _isNext=false;
        private int _currentPage=0;

        [Inject]
        public void Constructor(CollectionController controller)
        {
            _controller = controller;
            SetButtonInteractable(_controller.CurrentPage);
        }

        private void Start()
        {
            _controller.OnPageChange += SetButtonInteractable;
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(ChangePage);
        }

        private void ChangePage()
        {
            _controller.LoadPage(_isNext ? _currentPage + 1 : _currentPage - 1);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(ChangePage);
        }

        private void SetButtonInteractable(int page)
        {
            _currentPage = page;
            if (_isNext)
                _button.interactable = _controller.LastPage > page;
            else
                _button.interactable = _currentPage > 0;
        }

        private void OnDestroy()
        {
            _controller.OnPageChange -= SetButtonInteractable;
        }
    }
}