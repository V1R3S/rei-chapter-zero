using System;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The giant's light in the scene. LightMind decides where it looks. This script asks LightSight if the light reaches
    /// the hero, and shows the result: the same cone is the rule, the bright spot (World.shader) and the beam.
    /// </summary>
    [DefaultExecutionOrder(50)] // after the hero has moved
    public class LightBrain : MonoBehaviour
    {
        static readonly int LampPos = Shader.PropertyToID("_ReiLampPos"), LampDir = Shader.PropertyToID("_ReiLampDir"), LampColor = Shader.PropertyToID("_ReiLampColor");
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        const float Squint = 0.75f;  // how wide the light is while it is suspicious, like an eye that narrows
        const float WidthTime = 0.12f, ColorTime = 0.08f; // seconds, about
        const float HeadTurn = 0.4f;
        const float FirstPatience = 5f; // times longer until it is sure, in the first seconds of a game
        const float VillagePatience = 2f; // the same for the rest of the first place
        const float PassesNear = 9f, LearnedAfter = 0.7f, FirstPart = 41f; // metres from the edge of the light, seconds, metres along the street
        const float PastTheGround = 1.04f; // the beam ends a little below the ground

        [SerializeField] HeroMove hero;
        [SerializeField] LightSettings settings;
        [SerializeField] LightPath path;
        [Tooltip("The whole giant. It only moves while nobody can see it.")] [SerializeField] Transform giant;
        [Tooltip("Where the light comes from. It belongs to the giant.")] [SerializeField] Transform lamp;
        [Tooltip("The only light with shadows. It gives the shadow, World.shader the color.")] [SerializeField] Light spot;
        [SerializeField] MeshRenderer beam;
        [Tooltip("The glass of the lamp. It has the color of the light.")] [SerializeField] MeshRenderer glass;
        [Tooltip("Turns a little to where the light looks.")] [SerializeField] Transform head;

        public LightMind Mind { get; private set; }
        public LightState State => Mind.State;
        public LightSettings Settings => settings;
        public Vector3 Lamp => lamp.position;
        /// <summary>The light reaches the hero right now.</summary>
        public bool IsLit { get; private set; }
        /// <summary>For the opening and for tests: it cannot see anybody.</summary>
        public bool IsBlind { get; set; }
        /// <summary>The light stands still while the hero is caught.</summary>
        public bool IsHeld { get; set; }
        /// <summary>Metres to each side, as it is now.</summary>
        public float HalfWidth => path.halfWidth * width;
        public bool HasFollower { set => Mind.HasFollower = value; }
        /// <summary>The first place of a game: the light needs much longer to be sure, until the hero has let it pass once from the dark.</summary>
        public bool IsNew { set { isNew = value; hiddenFor = 0f; Mind.Patience = value ? FirstPatience : 1f; if (value) Mind.StartFar(hero.transform.position); } }
        public bool NeedsHelp { set => Mind.Help = value ? settings.helpSpeed : 1f; }

        public event Action<LightState> Changed;
        public event Action CaughtHero;

        MaterialPropertyBlock block;
        bool looksAtOnePoint, isNew;
        float beamPower = 1f;
        float hiddenFor;
        Vector3 chaseEdge, chaseEnd;
        float chaseSpeed;
        LightState last;
        int cover;
        float width = 1f, widthSpeed, red, redSpeed, breath = 1f, breathSpeed;

        void Awake()
        {
            cover = LayerMask.GetMask("Cover");
            block = new MaterialPropertyBlock();
            Mind = new LightMind(settings);
        }

        void OnDisable() => Shader.SetGlobalVector(LampPos, Vector4.zero);

        /// <summary>A place begins: the light searches here from now on.</summary>
        public void Begin(LightPath newPath)
        {
            path = newPath;
            path.ReadPoints();
            looksAtOnePoint = false;
            beamPower = 1f;
            Mind.Begin(path.At(hero.transform.position, false), path.HidingPlaces());
            if (isNew) Mind.StartFar(hero.transform.position);
        }

        /// <summary>Looks at one point and sees nobody. For the opening and the ending. bright: times the normal beam.</summary>
        public void LookOnlyAt(Vector3 point, float bright = 1f)
        {
            beamPower = bright;
            var round = new LookRound { speed = path.parts[0].speed };
            round.looks.Add(new LookAt(point, 1f));
            Mind.Begin(round, path.HidingPlaces());
            looksAtOnePoint = true;
        }

        public void SwitchOff() => Mind.SwitchOff();

        /// <summary>The last sprint: the front edge of the light runs from here to there.</summary>
        public void Chase(Vector3 from, Vector3 to, float metresPerSecond)
        {
            chaseEdge = from;
            chaseEnd = to;
            chaseSpeed = metresPerSecond;
            Mind.Chase(from);
        }

        public void StopChase() => Mind.StopChase();

        /// <summary>The giant sits somewhere else now, with its lamp exactly here. The size of the point is the size of the giant.</summary>
        public void MoveGiant(Transform lampPlace)
        {
            giant.localScale = lampPlace.localScale;
            giant.position += lampPlace.position - lamp.position;
        }

        /// <summary>After every catch it leaves the hero alone for a moment.</summary>
        public void LookAway()
        {
            if (State == LightState.Off || State == LightState.Away || State == LightState.Chase) return;
            Mind.LookAway();
        }

        /// <summary>The same while the picture is dark: when it opens again, the light is already somewhere else.</summary>
        public void BeGone()
        {
            if (State == LightState.Off || State == LightState.Chase) return;
            Mind.GoTo(path.At(hero.transform.position, false));
            Mind.LookAway();
            Mind.ArriveNow();
        }

        /// <summary>Would the light see somebody here if it looked this way?</summary>
        public bool CouldSee(Vector3 feet) => CouldSee(feet, hero.Velocity);
        /// <summary>The same for somebody who stands still here.</summary>
        public bool CouldSeeStanding(Vector3 feet) => CouldSee(feet, Vector3.zero);
        bool CouldSee(Vector3 feet, Vector3 speed) => State != LightState.Off && LightSight.IsOpen(Lamp, feet, cover) && !Hiding.InGrass(feet, speed);

        void Update()
        {
            if (IsHeld) return;
            Vector3 feet = hero.transform.position;
            IsLit = State != LightState.Off && !IsBlind && LightSight.Sees(Lamp, Mind.Aim, HalfWidth, feet, cover) && !Hiding.InGrass(feet, hero.Velocity);
            if (isNew) Learn(feet);
            if (!looksAtOnePoint && State != LightState.Off) Mind.GoTo(path.At(feet, CouldSee(feet)));
            if (State == LightState.Chase) RunAfter();
            Mind.Step(Time.deltaTime, IsLit, feet, hero.Velocity);
            Show();
            if (State != last) { last = State; Changed?.Invoke(last); }
            if (Mind.Caught) CaughtHero?.Invoke();
        }

        void Learn(Vector3 feet)
        {
            Vector3 to = Mind.Aim - feet;
            // Only who stands still in the dark has understood. Running past a house by chance does not count.
            if (hero.Velocity.sqrMagnitude < 1f && !CouldSee(feet) && new Vector2(to.x, to.z).magnitude < HalfWidth + PassesNear) hiddenFor += Time.deltaTime;
            if (hiddenFor > LearnedAfter || feet.z > FirstPart)
            {
                isNew = false;
                Mind.Patience = VillagePatience;
            }
        }

        void RunAfter()
        {
            chaseEdge = Vector3.MoveTowards(chaseEdge, chaseEnd, chaseSpeed * Mind.Help * Time.deltaTime);
            Vector3 way = (chaseEnd - chaseEdge).normalized;
            Mind.Chase(chaseEdge - way * LightSight.HalfLength(Lamp, chaseEdge, HalfWidth));
        }

        void Show()
        {
            bool on = State != LightState.Off;
            spot.enabled = beam.enabled = on;
            if (!on) { Shader.SetGlobalVector(LampPos, Vector4.zero); return; }

            width = Mathf.SmoothDamp(width, State == LightState.Suspicious ? Squint : 1f, ref widthSpeed, WidthTime);
            // Red means: it sees you. While it searches for somebody it has lost, the red gets dark and breathes.
            red = Mathf.SmoothDamp(red, State == LightState.Seen || State == LightState.Chase || State == LightState.Lost ? 1f : 0f, ref redSpeed, ColorTime);
            breath = Mathf.SmoothDamp(breath, State == LightState.Lost ? 0.62f + 0.16f * Mathf.Sin(Mind.Since * 7f) : 1f, ref breathSpeed, ColorTime);
            float strength = settings.strength;
            if (State == LightState.Suspicious) strength *= 1.2f + 0.25f * Mathf.Sin(Mind.Since * 32f); // it trembles
            // From one color to the other through the dark. In between them lies a yellow that means home.
            float full = Mathf.Lerp(0.3f, 1f, Mathf.Abs(2f * red - 1f)) * breath;
            Color color = Color.Lerp(settings.searching, settings.seeing, Mathf.InverseLerp(0.44f, 0.56f, red)) * full;
            color.a = 1f;

            Vector3 way = Mind.Aim - Lamp;
            float far = way.magnitude, half = LightSight.HalfAngle(HalfWidth, far);
            way /= far;
            spot.transform.SetPositionAndRotation(Lamp, Quaternion.LookRotation(way));
            spot.spotAngle = Mathf.Clamp(half * 2.2f, 1f, 170f); // a little wider, so the edge of the shadow map is never in the picture
            spot.range = settings.range;
            spot.shadowNearPlane = settings.nearPlane;

            Color linear = color.linear;
            Shader.SetGlobalVector(LampPos, new Vector4(Lamp.x, Lamp.y, Lamp.z, strength));
            Shader.SetGlobalVector(LampDir, new Vector4(way.x, way.y, way.z, Mathf.Cos(half * Mathf.Deg2Rad)));
            Shader.SetGlobalVector(LampColor, new Vector4(linear.r, linear.g, linear.b, Mathf.Cos(half * settings.brightPart * Mathf.Deg2Rad)));

            beam.transform.SetPositionAndRotation(Lamp, spot.transform.rotation);
            beam.transform.localScale = new Vector3(HalfWidth, HalfWidth, far * PastTheGround);
            block.SetColor(BaseColor, color * beamPower);
            beam.SetPropertyBlock(block);
            block.SetColor(BaseColor, color);
            if (glass) glass.SetPropertyBlock(block);

            // The head looks straight out of the mountain (-z) when it is not turned. It follows the light only a part of the way.
            if (head) head.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.back, way), HeadTurn);
        }
    }
}
