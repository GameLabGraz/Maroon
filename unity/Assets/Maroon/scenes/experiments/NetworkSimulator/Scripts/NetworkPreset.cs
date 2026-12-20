using System;
using UnityEngine;

namespace Maroon.ComputerScience.NetworkSimulator {
    public class NetworkPreset : ScriptableObject {
        public string NameKey;
        public DevicePreset[] Devices;
        [Tooltip("Connect devices by adding pairs of their indices")]
        public Vector2Int[] Cables;

        [Serializable]
        public struct DevicePreset {
            public NetworkDevice.DeviceType Type;
            public Vector2 Position;
        }
    }
}
