using System;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The giant's light in the scene. LightMind decides where it looks. This script asks LightSight if the light reaches
    /// the hero, and shows the result: the same cone is the rule, the bright spot (World.shader) and the beam in the air (Haze.hlsl).
    /// </summary>
    [DefaultExecutionOrder(50)] // after the hero has moved
    public class LightBrain : MonoBehaviour
    {
        static readonly int LampPos = Shader.PropertyToID("_ReiLampPos"), LampDir = Shader.PropertyToID("_ReiLampDir"), LampColor = Shader.PropertyToID("_ReiLampColor");
        static readonly int HazeTip = Shader.PropertyToID("_ReiHazeTip"), HazeWay = Shader.PropertyToID("_ReiHazeWay"), HazeRange = Shader.PropertyToID("_ReiHazeRange"), HazeColor = Shader.PropertyToID("_ReiHazeColor");
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        const float Squint = 0.75f;  // how wide the light is while it is suspicious, like an eye that narrows
        const float WidthTime = 0.12f, ColorTime = 0.08f; // seconds, about
        const float HeadTurn = 0.4f;
        const float FirstPatience = 5f; // times longer until it is sure, in the first seconds of a game
        const float Noticed = 4f; // seconds in the open until it comes to look
        const float FirstStep = 1f; // metres. Before you have moved that far it does not see you: at the start of a place and after every catch you may look around
        const float PassesNear = 9f, LearnedAfter = 0.7f, FirstPart = 41f; // metres from the edge of the light, seconds, metres along the street
        const float LampWide = 0.42f; // width of the beam at the lamp, as a part of its width on the ground
        const float HazeAtLamp = 0.4f, HazeAtEnd = 0.12f; // how bright the beam is in the air
        const float HazeIndoors = 0.3f; // under a roof you look out into the beam, you are not in it
        const int Feelers = 6; // rays that ask where the beam ends
        const float HazeAround = 0.4f; // when the camera is in the beam itself: you still see the place
        const float HazeLost = 0.05f;  // when the lamp is behind a rock and the beam points at you: a loose disc on the rock says nothing
        const float RoofAt = 14f; // metres
        const float EndTime = 0.15f, RoofTime = 0.3f; // seconds

        [SerializeField] HeroMove hero;
        [SerializeField] LightSettings settings;
        [SerializeField] LightPath path;
        [Tooltip("The whole giant. It only moves while nobody can see it.")] [SerializeField] Transform giant;
        [Tooltip("Where the light comes from. It belongs to the giant.")] [SerializeField] Transform lamp;
        [Tooltip("The only light with shadows. It gives the shadow, World.shader the color.")] [SerializeField] Light spot;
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
        public bool IsNew { set { isNew = value; hiddenFor = 0f; Mind.Patience = value ? FirstPatience : path.patience; if (value) Mind.StartFar(hero.transform.position); } }
        public bool NeedsHelp { set => Mind.Help = value ? settings.helpSpeed : 1f; }

        /// <summary>Where the head should look. GiantLife brings it there slowly: stone is heavy.</summary>
        public Quaternion HeadWants { get; private set; } = Quaternion.identity;
        bool hasLife;
        void Start() => hasLife = giant && giant.GetComponent<GiantLife>();

        public event Action<LightState> Changed;
        public event Action CaughtHero;

        MaterialPropertyBlock block;
        bool looksAtOnePoint, isNew, isWaiting;
        Vector3 startedAt;
        float beamPower = 1f;
        float hiddenFor, inTheOpen;
        Vector3 chaseEdge, chaseWay;
        float chaseSpeed;
        LightState last;
        int cover, solid;
        float beamEnd, endSpeed, indoors, indoorsSpeed, clear = 1f, clearSpeed;
        float width = 1f, widthSpeed, red, redSpeed, breath = 1f, breathSpeed;

        void Awake()
        {
            cover = LayerMask.GetMask("Cover");
            solid = LayerMask.GetMask("Cover", "Ground");
            block = new MaterialPropertyBlock();
            Mind = new LightMind(settings);
        }

        void OnDisable() => Darken();

        static void Darken()
        {
            Shader.SetGlobalVector(LampPos, Vector4.zero);
            Shader.SetGlobalVector(HazeColor, Vector4.zero);
        }

        /// <summary>A place begins: the light searches here from now on.</summary>
        public void Begin(LightPath newPath)
        {
            path = newPath;
            path.ReadPoints();
            looksAtOnePoint = false;
            beamPower = 1f;
            Mind.Begin(path.At(hero.transform.position, false), path.HidingPlaces());
            Mind.Patience = isNew ? FirstPatience : path.patience;
            inTheOpen = 0f;
            WaitForAStep();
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

        const float Leash = 2.1f, Lick = 0.55f; // metres between its edge and the hero in the last sprint
        const float ChaseTurn = 110f, ChaseAside = 3.2f; // degrees and metres per second it goes after you when you turn away
        const float Past = 1.6f; // metres its edge goes past you when it has you: then you stand in the light

        public void SwitchOff() => Mind.SwitchOff();

        /// <summary>The last sprint: the front edge of the light runs from here to there.</summary>
        public void Chase(Vector3 from, Vector3 to, float metresPerSecond)
        {
            chaseEdge = from;
            chaseWay = Flat(to - from).normalized;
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
            if (State == LightState.Off) return;
            Mind.StopChase(); // caught by what follows during the last sprint: the hunt is over too, or the red light sits on the hero when the picture opens
            WaitForAStep();
            Mind.GoTo(path.At(hero.transform.position, false));
            Mind.LookAway();
            Mind.ArriveNow();
        }

        /// <summary>Would the light see somebody here if it looked this way?</summary>
        public bool CouldSee(Vector3 feet) => CouldSee(feet, hero.Velocity);
        /// <summary>The same for somebody who stands still here.</summary>
        public bool CouldSeeStanding(Vector3 feet) => CouldSee(feet, Vector3.zero);
        bool CouldSee(Vector3 feet, Vector3 speed) => State != LightState.Off && LightSight.IsOpen(Lamp, feet, cover) && !Hiding.InGrass(feet, speed);

        void WaitForAStep()
        {
            isWaiting = true;
            startedAt = hero.transform.position;
        }

        void Update()
        {
            if (IsHeld) return;
            Vector3 feet = hero.transform.position;
            if ((feet - startedAt).sqrMagnitude > FirstStep * FirstStep) isWaiting = false;
            IsLit = State != LightState.Off && !IsBlind && !isWaiting && LightSight.Sees(Lamp, Mind.Aim, HalfWidth, feet, cover) && !Hiding.InGrass(feet, hero.Velocity);
            if (isNew) Learn(feet);
            bool open = CouldSee(feet);
            if (!looksAtOnePoint && State != LightState.Off) Mind.GoTo(path.At(feet, open));
            inTheOpen = open && !isNew && !isWaiting && !IsBlind && !looksAtOnePoint && State == LightState.Search ? inTheOpen + Time.deltaTime : 0f;
            if (inTheOpen > Noticed) { inTheOpen = 0f; Mind.ComeAndLook(feet); }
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
                Mind.Patience = path.patience;
            }
        }

        // It never touches whoever runs on. But it stays right behind and licks at the heels, so you see it. It comes after the
        // hero itself: a step aside does not help, and nobody waits beside its way until it has passed.
        void RunAfter()
        {
            Vector3 feet = hero.transform.position, to = Flat(feet - chaseEdge);
            if (Vector3.Dot(to, chaseWay) > 0f && to.sqrMagnitude > 0.25f) chaseWay = Vector3.RotateTowards(chaseWay, to.normalized, ChaseTurn * Mathf.Deg2Rad * Time.deltaTime, 0f);
            chaseEdge += chaseWay * (chaseSpeed * Mind.Help * Time.deltaTime);
            float ahead = Vector3.Dot(feet - chaseEdge, chaseWay), most = Leash + Lick * Mathf.Sin(Mind.Since * 3.4f);
            if (ahead > most) chaseEdge += chaseWay * (ahead - most);
            else if (ahead < -Past) chaseEdge += chaseWay * (ahead + Past); // it has the hero. It does not run on without them
            Vector3 aside = Flat(feet - chaseEdge);
            aside -= chaseWay * Vector3.Dot(aside, chaseWay);
            chaseEdge += Vector3.ClampMagnitude(aside, ChaseAside * Time.deltaTime);
            chaseEdge.y = feet.y;
            Mind.Chase(chaseEdge - chaseWay * LightSight.HalfLength(Lamp, chaseEdge, HalfWidth));
        }

        static Vector3 Flat(Vector3 way) => new Vector3(way.x, 0f, way.z);

        void Show()
        {
            bool on = State != LightState.Off;
            spot.enabled = on;
            if (!on) { Darken(); return; }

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
            spot.shadowNearPlane = Mathf.Max(settings.nearPlane, far * settings.shadowsFrom);

            Color linear = color.linear;
            Shader.SetGlobalVector(LampPos, new Vector4(Lamp.x, Lamp.y, Lamp.z, strength));
            Shader.SetGlobalVector(LampDir, new Vector4(way.x, way.y, way.z, Mathf.Cos(half * Mathf.Deg2Rad)));
            Shader.SetGlobalVector(LampColor, new Vector4(linear.r, linear.g, linear.b, Mathf.Cos(half * settings.brightPart * Mathf.Deg2Rad)));

            ShowBeam(way, far, linear);
            block.SetColor(BaseColor, color);
            if (glass) glass.SetPropertyBlock(block);

            // The head looks straight out of the mountain (-z) when it is not turned. It follows the light only a part of the way.
            HeadWants = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.back, way), HeadTurn);
            if (head && !hasLife) head.rotation = HeadWants; // GiantLife turns it with weight
        }

        // The beam in the air: a cone that is already a little wide at the lamp and ends where the light hits something.
        void ShowBeam(Vector3 way, float far, Color linear)
        {
            float end = 0f;
            Vector3 right = Vector3.Cross(Vector3.up, way).normalized, up = Vector3.Cross(way, right);
            for (int i = 0; i < Feelers; i++)
            {
                float turn = i * Mathf.PI * 2f / Feelers;
                Vector3 to = way * far + (right * Mathf.Cos(turn) + up * Mathf.Sin(turn)) * (HalfWidth * 0.6f);
                end += Physics.Raycast(Lamp, to, out RaycastHit hit, settings.range, solid, QueryTriggerInteraction.Ignore) ? hit.distance : far;
            }
            end /= Feelers;
            beamEnd = beamEnd <= 0f || Mathf.Abs(end - beamEnd) > 60f ? end : Mathf.SmoothDamp(beamEnd, end, ref endSpeed, EndTime);

            Vector3 head = hero.transform.position + Vector3.up;
            Camera view = Camera.main;
            bool roof = Physics.Raycast(head, Vector3.up, RoofAt, cover, QueryTriggerInteraction.Ignore) && view && Physics.Raycast(view.transform.position, Vector3.up, RoofAt, cover, QueryTriggerInteraction.Ignore);
            indoors = Mathf.SmoothDamp(indoors, roof ? 1f : 0f, ref indoorsSpeed, RoofTime);

            float behind = far * LampWide / (1f - LampWide), side = HalfWidth / (far + behind), cos2 = 1f / (1f + side * side);
            Vector3 tip = Lamp - way * behind;
            clear = Mathf.SmoothDamp(clear, view ? Clear(view.transform.position, tip, way, side) : 1f, ref clearSpeed, RoofTime);
            float strong = beamPower * Mathf.Lerp(1f, HazeIndoors, indoors) * clear;
            Shader.SetGlobalVector(HazeTip, new Vector4(tip.x, tip.y, tip.z, cos2));
            Shader.SetGlobalVector(HazeWay, new Vector4(way.x, way.y, way.z, side * 2f));
            Shader.SetGlobalVector(HazeRange, new Vector4(behind, behind + beamEnd, HazeAtLamp * strong, HazeAtEnd * strong));
            Shader.SetGlobalVector(HazeColor, new Vector4(linear.r, linear.g, linear.b, 1f));
        }

        // How strong the beam is for a camera that stands in it or looks into it.
        float Clear(Vector3 from, Vector3 tip, Vector3 way, float side)
        {
            float along = Vector3.Dot(from - tip, way);
            if (along <= 0f) return 1f;
            float aside = (from - tip - way * along).magnitude / (along * side); // 1 is the skin of the beam
            float inside = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.7f, 1.4f, aside));
            bool lost = Physics.Linecast(from, Lamp, solid, QueryTriggerInteraction.Ignore);
            float towards = lost ? 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.2f, 2.6f, aside)) : 0f;
            return Mathf.Min(Mathf.Lerp(1f, HazeAround, inside), Mathf.Lerp(1f, HazeLost, towards));
        }
    }
}
