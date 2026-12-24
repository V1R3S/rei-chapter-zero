using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Whoever could leave their house already sits in the bus: a dark shape in the window. When a house goes dark on your way, its place stays empty.
    /// The same people are in the ending.
    /// </summary>
    public class BusRiders : MonoBehaviour
    {
        [SerializeField] RunState run;
        [Tooltip("In the order in which the houses go dark.")] [SerializeField] Renderer[] riders;

        void OnEnable()
        {
            run.HouseWentDark += WentDark;
            run.LightsCameBack += Show;
        }

        void OnDisable()
        {
            run.HouseWentDark -= WentDark;
            run.LightsCameBack -= Show;
        }

        void Start() => Show(run.Lights);

        void WentDark(int house, int left) => Show(left);

        void Show(int lights)
        {
            for (int i = 0; i < riders.Length; i++) riders[i].enabled = i >= riders.Length - lights;
        }
    }
}
