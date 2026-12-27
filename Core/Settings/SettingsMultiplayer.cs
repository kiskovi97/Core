using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Kiskovi.Core
{
    public class SettingsMultiplayer : MonoBehaviour
    {
        [SerializeField]
        private Toggle _toggle;

        [Inject]
        private ISettingsTable _settingsTable;

        private void OnEnable()
        {
            _toggle.onValueChanged.AddListener(OnToggleChanged);
            _toggle.isOn = _settingsTable.IsMultiplayer;
        }

        private void OnDisable()
        {
            if (_toggle != null)
                _toggle.onValueChanged.RemoveListener(OnToggleChanged);
        }

        private void OnToggleChanged(bool multiplayer)
        {
            _settingsTable.IsMultiplayer = multiplayer;
        }
    }
}
