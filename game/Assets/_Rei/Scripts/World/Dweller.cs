using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Somebody behind a lit window, as a shadow play. You see them from the side at their evening work: one sews, one rocks
    /// in a chair, one winds a clock. Then they stop, and slowly turn the head towards you, with two small eyes that glow.
    /// Sometimes one is there, and the next time you look it is not. They duck when the giant's light comes near.
    /// When the house goes dark, nobody is there any more. No rule of the game knows about them.
    /// </summary>
    public class Dweller : MonoBehaviour
    {
        public enum Work { Sews, Rocks, WindsAClock, Stirs, Hammers, Cuts, Reads, Spins }

        const float Near = 7.5f;                         // metres from the light where they get scared
        const float Seen = 45f;                          // metres from the hero. Farther away nobody could tell
        const float Notices = 17f;                       // metres from the hero where they may look up
        const float DuckTime = 0.07f, RiseTime = 0.35f;  // seconds, about
        const float TurnTime = 1.5f;                     // seconds for the head to come round. Slow is what makes it creepy
        const float Lean = 7f;                           // degrees towards the hero

        [SerializeField] HeroMove hero;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] Work work;
        [Tooltip("The puppet seen from the side, with its parts.")] [SerializeField] Transform side;
        [SerializeField] Transform body, head, arm, prop;
        [Tooltip("The same person from the front: it looks at you.")] [SerializeField] Transform front;

        enum Mood { Works, Stops, TurnsToYou, Stares, TurnsAway, Gone }
        Mood mood = Mood.Works;
        float clock, moodTime, up, upSpeed, lean, leanSpeed, turned, beat;
        Vector3 size, sideSize, frontSize;
        Quaternion straight, headHome, armHome, propHome, bodyHome;
        float wait; // seconds until it dares to come up again after the light

        void Awake()
        {
            size = transform.localScale; straight = transform.localRotation;
            sideSize = side.localScale; frontSize = front.localScale;
            bodyHome = body.localRotation; headHome = head.localRotation; armHome = arm.localRotation; propHome = prop ? prop.localRotation : Quaternion.identity;
            clock = Random.Range(0f, 20f); moodTime = Random.Range(3f, 9f);
            Show(0f);
        }

        void Show(float much)
        {
            up = much; upSpeed = 0f;
            transform.localScale = new Vector3(size.x, size.y * Mathf.Max(much, 0.001f), size.z);
        }

        void Update()
        {
            Vector3 toHero = hero.transform.position - transform.position;
            if (!hero.gameObject.activeInHierarchy || toHero.sqrMagnitude > Seen * Seen)
            {
                if (up > 0f) Show(0f); // nobody is left when the last picture shows the village again
                return;
            }
            float time = Time.deltaTime;
            clock += time; moodTime -= time;
            bool isScared = giantsLight.State != LightState.Off && (giantsLight.Mind.Aim - transform.position).sqrMagnitude < Near * Near;
            wait = isScared ? Random.Range(0.8f, 1.6f) : wait - time;
            // You stand where the window looks to, and close enough to feel watched.
            bool couldSee = toHero.sqrMagnitude < Notices * Notices && Vector3.Dot(toHero.normalized, -transform.forward) > 0.2f;
            Camera eye = Camera.main;
            bool youLook = eye && Vector3.Dot(eye.transform.forward, (transform.position - eye.transform.position).normalized) > 0.55f;

            switch (mood)
            {
                case Mood.Works:
                    if (moodTime <= 0f)
                    {
                        // Now and then nobody is at the window, but only while you look somewhere else: you never see anybody leave.
                        if (!youLook && Random.value < 0.35f) Go(Mood.Gone, Random.Range(5f, 12f));
                        else if (couldSee) Go(Mood.Stops, Random.Range(0.5f, 0.9f));
                        else moodTime = Random.Range(2f, 5f);
                    }
                    break;
                case Mood.Stops: if (moodTime <= 0f) Go(Mood.TurnsToYou, TurnTime); break;
                case Mood.TurnsToYou: if (moodTime <= 0f) Go(Mood.Stares, Random.Range(3.5f, 7f)); break;
                case Mood.Stares: if (moodTime <= 0f && !couldSee || moodTime < -6f) Go(Mood.TurnsAway, TurnTime * 0.7f); break;
                case Mood.TurnsAway: if (moodTime <= 0f) Go(Mood.Works, Random.Range(6f, 14f)); break;
                case Mood.Gone: if (moodTime <= 0f && !youLook) Go(Mood.Works, Random.Range(4f, 9f)); break;
            }

            // The turn: a paper figure that comes round on its stick. From the side it gets narrow, then the face is there.
            float wanted = mood == Mood.TurnsToYou || mood == Mood.Stares ? 1f : 0f;
            turned = Mathf.MoveTowards(turned, wanted, time / (wanted > 0.5f ? TurnTime : TurnTime * 0.7f));
            float round = Mathf.SmoothStep(0f, 1f, turned);
            side.localScale = new Vector3(sideSize.x * Mathf.Max(Mathf.Cos(round * Mathf.PI), 0.001f), sideSize.y, sideSize.z);
            front.localScale = new Vector3(frontSize.x * Mathf.Max(-Mathf.Cos(round * Mathf.PI), 0.001f), frontSize.y, frontSize.z);

            float goal = isScared || wait > 0.9f || mood == Mood.Gone ? 0f : wait > 0f ? 0.45f : 1f;
            up = Mathf.SmoothDamp(up, goal, ref upSpeed, isScared ? DuckTime : RiseTime);
            transform.localScale = new Vector3(size.x, size.y * Mathf.Max(up, 0.001f), size.z);

            // While it stares it leans a little to where you are.
            float sideways = Vector3.Dot(toHero.normalized, transform.right);
            lean = Mathf.SmoothDamp(lean, mood == Mood.Stares ? sideways * Lean : 0f, ref leanSpeed, 0.6f);
            transform.localRotation = straight * Quaternion.Euler(0f, 0f, -lean);

            if (mood == Mood.Works) beat += time; // the work stands still while it listens, turns and stares
            AtWork(beat, mood == Mood.Works ? 1f : 0f);
        }

        void Go(Mood next, float seconds) { mood = next; moodTime = seconds; }

        static float Swing(float t, float perSecond) => Mathf.Sin(t * perSecond * Mathf.PI * 2f);

        // Every work has its own beat. Turns are around the window's own depth: the puppets are flat.
        void AtWork(float t, float busy)
        {
            float nod = Swing(t, 0.23f) * 3f;
            Quaternion armTurn = Quaternion.identity, propTurn = Quaternion.identity, headTurn = Quaternion.Euler(0f, 0f, -9f + nod), bodyTurn = Quaternion.identity;
            switch (work)
            {
                case Work.Sews:
                {
                    // In through the cloth, and the thread is pulled out long. Again.
                    float stitch = Mathf.Repeat(t * 0.55f, 1f), pull = stitch < 0.35f ? Mathf.SmoothStep(0f, 1f, stitch / 0.35f) : 1f - Mathf.SmoothStep(0f, 1f, (stitch - 0.35f) / 0.65f);
                    armTurn = Quaternion.Euler(0f, 0f, pull * 42f);
                    headTurn = Quaternion.Euler(0f, 0f, -14f + pull * 5f);
                    break;
                }
                case Work.Rocks:
                {
                    float rock = Swing(t, 0.33f) * 7f;
                    bodyTurn = propTurn = Quaternion.Euler(0f, 0f, rock);
                    headTurn = Quaternion.Euler(0f, 0f, -rock * 0.5f);
                    armTurn = Quaternion.Euler(0f, 0f, -12f - rock * 0.4f);
                    break;
                }
                case Work.WindsAClock:
                {
                    // The arm goes up to the clock and turns the key three times. Then it listens. The pendulum never stops.
                    float round = Mathf.Repeat(t * 0.16f, 1f), reach = Mathf.SmoothStep(0f, 1f, Mathf.Min(round, 0.75f - round) * 8f);
                    armTurn = Quaternion.Euler(0f, 0f, reach * (58f + Swing(t, 1.4f) * 7f));
                    headTurn = Quaternion.Euler(0f, 0f, reach * 12f - 4f);
                    propTurn = Quaternion.Euler(0f, 0f, Swing(clock, 0.5f) * 16f);
                    break;
                }
                case Work.Stirs:
                    armTurn = Quaternion.Euler(0f, 0f, -16f + Swing(t, 0.55f) * 13f);
                    bodyTurn = Quaternion.Euler(0f, 0f, Swing(t, 0.55f) * 1.5f);
                    break;
                case Work.Hammers:
                {
                    // Up slowly, down fast, a short rest.
                    float blow = Mathf.Repeat(t * 0.8f, 1f), high = blow < 0.6f ? Mathf.SmoothStep(0f, 1f, blow / 0.6f) : blow < 0.68f ? 1f - (blow - 0.6f) / 0.08f : 0f;
                    armTurn = Quaternion.Euler(0f, 0f, high * 52f - 6f);
                    headTurn = Quaternion.Euler(0f, 0f, -12f + (blow > 0.68f && blow < 0.76f ? 4f : 0f));
                    break;
                }
                case Work.Cuts:
                {
                    float snip = Mathf.Abs(Swing(t, 0.9f));
                    propTurn = Quaternion.Euler(0f, 0f, -snip * 22f);
                    armTurn = Quaternion.Euler(0f, 0f, Mathf.Repeat(t * 0.12f, 1f) * 14f - 7f);
                    break;
                }
                case Work.Reads:
                {
                    // It reads for a long time. Then one page goes over.
                    float page = Mathf.Repeat(t * 0.11f, 1f), over = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.86f, 1f, page));
                    propTurn = Quaternion.Euler(0f, 0f, over * 130f);
                    armTurn = Quaternion.Euler(0f, 0f, Mathf.Sin(over * Mathf.PI) * 24f);
                    headTurn = Quaternion.Euler(0f, 0f, -12f + Mathf.Repeat(t * 0.11f, 1f) * 6f);
                    break;
                }
                case Work.Spins:
                    propTurn = Quaternion.Euler(0f, 0f, -t * 150f);
                    armTurn = Quaternion.Euler(0f, 0f, Swing(t, 0.42f) * 9f);
                    break;
            }
            body.localRotation = bodyHome * bodyTurn;
            head.localRotation = headHome * headTurn;
            arm.localRotation = armHome * armTurn;
            if (prop) prop.localRotation = propHome * propTurn;
        }
    }
}
