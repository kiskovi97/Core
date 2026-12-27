using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Kiskovi.Core
{
    public class SettingsMultiplayer : MonoBehaviour
    {
        [Inject]
        private ISettingsTable settings;
        public Toggle toggle;

        private void OnEnable()
        {
            settings.IsMultiplayer = toggle.isOn;
            toggle.onValueChanged.AddListener(OnValueChanged);
        }

        private void OnDisable()
        {
            toggle.onValueChanged.RemoveListener(OnValueChanged);
        }

        private void OnValueChanged(bool newValue)
        {
            settings.IsMultiplayer = newValue;
        }
    }
}
