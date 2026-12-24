using TMPro;
using UnityEngine;

namespace Asteroids
{
    public class PlayerHudView : MonoBehaviour
    {
        [field: SerializeField]
        public TextMeshProUGUI PlayerStats { get; private set; }


        public void ChangeHUDStats(string hudStats)
        {
            PlayerStats.SetText(hudStats);
        }
    }
}