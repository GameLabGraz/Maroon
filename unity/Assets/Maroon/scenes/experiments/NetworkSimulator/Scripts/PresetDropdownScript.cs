using GEAR.Localization.DropDown;
using TMPro;
using UnityEngine;

namespace Maroon.ComputerScience.NetworkSimulator {
    [RequireComponent(typeof(TMP_Dropdown))]
    public class PresetDropdownScript : LocalizedDropDownTMP {
        private TMP_Dropdown dropdown;
        [SerializeField]
        private NetworkPreset[] networkPresets;

        private new void Start() {
            dropdown = GetComponent<TMP_Dropdown>();
            dropdown.options.Clear();
            dropdown.options.Add(new("Preset0"));
            foreach(var preset in networkPresets) {
                dropdown.options.Add(new(preset.NameKey));
            }
            base.Start();

          dropdown.onValueChanged.AddListener(ValueChanged);
        }

        private void ValueChanged(int index) {
            if(index > 0 && index <= networkPresets.Length) {
                NetworkSimulationController.Instance.LoadPreset(networkPresets[index - 1]);
            }
            dropdown.value = 0;
        }

    }
}