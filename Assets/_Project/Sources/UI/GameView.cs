using UnityEngine;

namespace Asteroids
{
    public class GameView : MonoBehaviour
    {
        [field: SerializeField]
        public PlayerHudView PlayerHudView { get; private set; }

        [field: SerializeField]
        public ScoreView ScoreView { get; private set; }

        [field: SerializeField]
        public RestartPanelView RestartPanelView { get; private set; }
        
        [field: SerializeField]
        public ContinueAdOfferView ContinueAdOfferView { get; private set; }
    }
}