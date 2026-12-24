using System;
using UnityEngine;
using UnityEngine.UI;

namespace Asteroids
{
    public class ContinueAdOfferView : MonoBehaviour
    {
        [field: SerializeField]
        public Image GameOverWithAdsPanel { get; private set; }
        
        [field: SerializeField]
        public Button SkipAdButton { get; private set; }
        
        [field: SerializeField]
        public Button ContinueWithAdButton { get; private set; }
        
        public event Action ContinueWithAdButtonClicked;
        public event Action SkipAdButtonClicked;
        

        private void OnEnable()
        {
            ContinueWithAdButton.onClick.AddListener(OnContinueButtonClicked);
            SkipAdButton.onClick.AddListener(OnSkipAdButtonClicked);
        }

        private void OnDisable()
        {
            ContinueWithAdButton.onClick.RemoveListener(OnContinueButtonClicked);
            SkipAdButton.onClick.RemoveListener(OnSkipAdButtonClicked);
        }

        public void SetEnabled(bool panelEnabled)
        {
            GameOverWithAdsPanel.gameObject.SetActive(panelEnabled);
        }
        
        private void OnContinueButtonClicked()
        {
            ContinueWithAdButtonClicked?.Invoke();
        }

        private void OnSkipAdButtonClicked()
        {
            SkipAdButtonClicked?.Invoke();
        }
    }
}