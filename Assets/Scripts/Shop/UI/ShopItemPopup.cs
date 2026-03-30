using TMPro;
using UnityEngine;

namespace Project.Shop
{
    public class ShopItemPopup : MonoBehaviour
    {
        [SerializeField] private Vector3 _offSet = Vector3.zero;
        [SerializeField] private TextMeshProUGUI _tipText;

        public void OpenPopup(Vector3 pos, string text)
        {
            _tipText.text = text;
            transform.position = pos + _offSet;
            gameObject.SetActive(true);
        }

        public void ClosePopup()
        {
            _tipText.text = string.Empty;
            transform.position = Vector3.zero;
            gameObject.SetActive(false);
        }
    }
}