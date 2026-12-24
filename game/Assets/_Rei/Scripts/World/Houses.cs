using System.Collections;
using UnityEngine;

namespace Rei
{
    /// <summary>The eight houses are the score. For every catch the next one goes dark, always in the same order.</summary>
    public class Houses : MonoBehaviour
    {
        // Seconds between on and off: a lamp that fights, and dies.
        static readonly float[] Flicker = { 0.05f, 0.09f, 0.06f, 0.16f, 0.05f, 0.05f };

        [SerializeField] RunState run;
        [Tooltip("In the order in which they go dark. Each one holds the windows and lamps of one house.")]
        [SerializeField] Transform[] houses;
        [SerializeField] Material dark;

        const string ShineName = "Shine";

        Renderer[][] windows;
        Material[][] lit;
        Glow[][] glows;           // the warm light in front of the windows
        Renderer[][] shines;      // and what it does to the mist and the wet ground (Shine.shader)
        ParticleSystem[][] smoke; // nobody is home any more: the fire goes out too

        void Awake()
        {
            windows = new Renderer[houses.Length][];
            lit = new Material[houses.Length][];
            glows = new Glow[houses.Length][];
            shines = new Renderer[houses.Length][];
            smoke = new ParticleSystem[houses.Length][];
            for (int i = 0; i < houses.Length; i++)
            {
                Renderer[] all = System.Array.FindAll(houses[i].GetComponentsInChildren<Renderer>(true), r => r is MeshRenderer);
                windows[i] = System.Array.FindAll(all, r => r.name != ShineName);
                shines[i] = System.Array.FindAll(all, r => r.name == ShineName);
                glows[i] = houses[i].GetComponentsInChildren<Glow>(true);
                smoke[i] = houses[i].GetComponentsInChildren<ParticleSystem>(true);
                lit[i] = System.Array.ConvertAll(windows[i], w => w.sharedMaterial);
            }
        }

        void OnEnable()
        {
            run.HouseWentDark += GoDark;
            run.LightsCameBack += ComeBack;
            ComeBack(run.Lights); // it was off while the hero was in another place
        }

        void OnDisable()
        {
            run.HouseWentDark -= GoDark;
            run.LightsCameBack -= ComeBack;
        }

        /// <summary>Only for the scene of the lost night.</summary>
        public void LightUp(int house)
        {
            StopAllCoroutines(); // it may still be dying from the catch
            Switch(house, true);
        }

        public void GoOut(int house) => StartCoroutine(Die(house));

        void GoDark(int house, int left) => StartCoroutine(Die(house));

        // The houses that are already dark stay dark. The others burn.
        void ComeBack(int lights)
        {
            StopAllCoroutines();
            for (int i = 0; i < houses.Length; i++) Switch(i, i >= houses.Length - lights);
        }

        IEnumerator Die(int house)
        {
            bool on = false;
            foreach (float seconds in Flicker)
            {
                Switch(house, on);
                on = !on;
                yield return new WaitForSeconds(seconds);
            }
            Switch(house, false);
        }

        void Switch(int house, bool on)
        {
            for (int i = 0; i < windows[house].Length; i++) windows[house][i].sharedMaterial = on ? lit[house][i] : dark;
            foreach (Glow glow in glows[house]) glow.enabled = on;
            foreach (Renderer shine in shines[house]) shine.enabled = on;
            foreach (ParticleSystem puffs in smoke[house]) if (on) puffs.Play(); else puffs.Stop();
        }
    }
}
