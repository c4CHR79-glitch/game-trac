using UnityEngine;
using UnityEngine.UI;

namespace GameTrac
{
    public sealed class VehicleHud : MonoBehaviour
    {
        [SerializeField] private GameTrac.VehicleController vehicle;
        [SerializeField] private Text speedText;
        [SerializeField] private Text gearText;

        private void Update()
        {
            if (!vehicle) return;
            if (speedText) speedText.text = $"{vehicle.SpeedKmh:000} KM/H";
            if (gearText) gearText.text = vehicle.Gear == 0 ? "N" : $"R{vehicle.Gear}";
        }
    }
}
