using UnityEngine;
using System.Collections.Generic;

namespace Przetaina
{
    public sealed class StoryWorld : MonoBehaviour
    {
        Transform viewpoint, rope, tablet, fordBell, carriedBell, oakBell, clapper, shelteringHand;
        readonly Transform[] pilgrims = new Transform[3];
        readonly GameObject[] cloaks = new GameObject[3];
        readonly List<Object> generated = new List<Object>();
        Material bark, wood, iron, bronze, stone, leaves, clay, flame;
        Mesh bellShape, cloakShape;
        AudioSource effects, wind;
        AudioClip toll, tap, step;
        StoryStage stage;
        float mist, clock, nextTap, bankApproach, bankTarget;
        const float BankLimit = 3.2f;
        int lastFootfall;
        public int RingCount { get; private set; }

        public void Initialize(Transform camera)
        {
            viewpoint = camera;
            mist = RenderSettings.fogDensity;
            bark = Resources.Load<Material>("OakBark");
            wood = Paint("Drewno", new Color(.36f,.24f,.13f));
            iron = Paint("Kute żelazo", new Color(.17f,.18f,.18f), .45f);
            bronze = Paint("Spiż", new Color(.81f,.51f,.19f), .58f);
            stone = Paint("Otoczaki", new Color(.48f,.50f,.47f));
            leaves = Paint("Liście dębu", new Color(.22f,.33f,.14f));
            clay = Paint("Wypalona glina", new Color(.83f,.52f,.28f));
            flame = Paint("Płomień", new Color(1f,.75f,.25f));
            flame.EnableKeyword("_EMISSION");
            flame.SetColor("_EmissionColor", new Color(2.4f,1.3f,.24f));
            bellShape = TurnedMesh("Klosz", new Vector2(.48f,0), new Vector2(.5f,.07f),
                new Vector2(.34f,.23f), new Vector2(.26f,.59f), new Vector2(.19f,.69f), new Vector2(0,.72f));
            cloakShape = TurnedMesh("Płaszcz", new Vector2(.45f,0), new Vector2(.29f,.95f),
                new Vector2(.22f,1.23f), new Vector2(0,1.28f));

            BuildOak();
            BuildHut();
            BuildFord();
            carriedBell = Bell("Dzwon w dłoni", viewpoint, new Vector3(.32f,-.27f,.7f), .34f);
            BuildPilgrims();
            BuildAudio();
            Apply(StoryStage.Hook);
        }

        Material Paint(string label, Color color, float metal = 0)
        {
            var material = new Material(bark) { name = label, mainTexture = null, color = color };
            material.SetFloat("_Metallic", metal);
            material.SetFloat("_Glossiness", .23f + metal * .5f);
            generated.Add(material);
            return material;
        }

        static Transform Group(string label, Transform parent, Vector3 position)
        {
            var item = new GameObject(label).transform;
            item.SetParent(parent, false);
            item.localPosition = position;
            return item;
        }

        static Transform Solid(string label, Transform parent, PrimitiveType type,
            Material surface, Vector3 position, Vector3 size)
        {
            var item = GameObject.CreatePrimitive(type);
            item.name = label;
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.transform.localScale = size;
            item.GetComponent<Renderer>().sharedMaterial = surface;
            Destroy(item.GetComponent<Collider>());
            return item.transform;
        }

        static Transform Beam(string label, Transform parent, Material material,
            Vector3 from, Vector3 to, float thickness)
        {
            Vector3 axis = to - from;
            var rod = Solid(label, parent, PrimitiveType.Cylinder, material, (from + to) / 2,
                new Vector3(thickness, axis.magnitude / 2, thickness));
            rod.localRotation = Quaternion.FromToRotation(Vector3.up, axis);
            return rod;
        }

        Mesh TurnedMesh(string label, params Vector2[] profile)
        {
            const int sides = 16;
            var points = new Vector3[profile.Length * sides];
            var indices = new List<int>();
            for (int row = 0; row < profile.Length; row++)
            {
                for (int i = 0; i < sides; i++)
                {
                    float angle = 2 * Mathf.PI * i / sides;
                    int a = row * sides + i, b = row * sides + (i + 1) % sides;
                    points[a] = new Vector3(Mathf.Cos(angle)*profile[row].x, profile[row].y,
                        Mathf.Sin(angle)*profile[row].x);
                    if (row + 1 < profile.Length)
                        indices.AddRange(new[] { a, a+sides, b, b, a+sides, b+sides });
                }
            }
            var mesh = new Mesh { name = label, vertices = points, triangles = indices.ToArray() };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            generated.Add(mesh);
            return mesh;
        }

        static Transform Sculpture(string label, Transform parent, Material material, Mesh mesh, Vector3 position)
        {
            var item = Group(label, parent, position);
            item.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            item.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
            return item;
        }

        Transform Bell(string label, Transform parent, Vector3 position, float scale)
        {
            var bell = Sculpture(label, parent, bronze, bellShape, position);
            bell.localScale = Vector3.one * scale;
            var tongue = Solid("Serce", bell, PrimitiveType.Sphere, iron, new Vector3(0,-.04f,0), Vector3.one*.19f);
            Beam("Obręcz", bell, iron, new Vector3(-.12f,.68f,0), new Vector3(-.12f,.92f,0), .055f);
            Beam("Obręcz", bell, iron, new Vector3(.12f,.68f,0), new Vector3(.12f,.92f,0), .055f);
            Beam("Obręcz", bell, iron, new Vector3(-.12f,.92f,0), new Vector3(.12f,.92f,0), .055f);
            if (label == "Dzwon w brodzie") clapper = tongue;
            return bell;
        }

        Transform Landmark(string label, float distance, float offset)
        {
            Vector3 position = ForestTrail.Position(distance);
            return Group(label, transform, new Vector3(position.x+offset,0,distance));
        }

        void BuildOak()
        {
            var oak = Landmark("Dąb drogowy", ForestStory.Oak, -2.05f);
            Beam("Pień", oak, bark, Vector3.zero, new Vector3(-.4f,5.7f,.25f), 1.4f);
            Beam("Konar", oak, bark, new Vector3(-.25f,3.8f,0), new Vector3(1.65f,3.4f,.55f), .48f);
            Beam("Gałąź", oak, bark, new Vector3(1.65f,3.4f,.55f), new Vector3(2.8f,4.7f,.75f), .23f);
            for (int i = 0; i < 6; i++)
            {
                float angle = i * 2.4f;
                Vector3 end = new Vector3(2f*Mathf.Cos(angle),5.6f+i*.21f,2f*Mathf.Sin(angle));
                Beam("Konar", oak, bark, new Vector3(-.3f,4.2f,0), end, .44f);
                Solid("Korona", oak, PrimitiveType.Sphere, leaves, end, new Vector3(3.6f,2.1f,3.2f));
            }
            Beam("Hak", oak, iron, new Vector3(1.22f,3.5f,.52f), new Vector3(1.22f,2.39f,.52f), .10f);
            Beam("Łuk haka", oak, iron, new Vector3(1.22f,2.39f,.52f), new Vector3(1.52f,2.39f,.52f), .12f);
            Beam("Koniec haka", oak, iron, new Vector3(1.52f,2.39f,.52f), new Vector3(1.57f,2.65f,.52f), .10f);
            rope = Beam("Osmalony sznur", oak, wood, new Vector3(1.32f,2.43f,.52f), new Vector3(1.4f,2.06f,.55f), .09f);
            oakBell = Bell("Dzwon na haku", oak, new Vector3(1.40f,1.55f,.52f), .95f);
        }

        void BuildHut()
        {
            var hut = Landmark("Szałas węglarza", ForestStory.Hut, 2.75f);
            for (int i = -1; i <= 1; i += 2)
            {
                for (int j = -1; j <= 1; j += 2)
                    Beam("Słup", hut, wood, new Vector3(i,0,j), new Vector3(i,2.3f,j), .18f);
                var roof = Solid("Połać", hut, PrimitiveType.Cube, bark,
                    new Vector3(.62f*i,2.53f,0), new Vector3(1.55f,.17f,3.3f));
                roof.localRotation = Quaternion.Euler(0,0,-23*i);
            }
            Solid("Mielerz", hut, PrimitiveType.Sphere, iron, new Vector3(.6f,0,2.5f), new Vector3(3,2,3));
            tablet = Group("Tabliczka", hut, new Vector3(-1.45f,1.65f,0));
            Solid("Glina", tablet, PrimitiveType.Cube, clay, Vector3.zero, new Vector3(1.42f,.85f,.12f));
            Beam("Sznurek", hut, wood, new Vector3(-1.45f,2.05f,0), new Vector3(-1.45f,2.24f,0), .045f);
            Beam("Gałąź", tablet, iron, new Vector3(-.6f,-.12f,-.08f), new Vector3(-.43f,.14f,-.08f), .05f);
            Beam("Złamanie", tablet, iron, new Vector3(-.45f,.04f,-.08f), new Vector3(-.29f,.01f,-.08f), .05f);
            Sculpture("Znak dzwonu", tablet, iron, bellShape, new Vector3(0,-.15f,-.08f)).localScale = new Vector3(.44f,.48f,.12f);
            Sculpture("Odcisk dzwonu", tablet, bronze, bellShape, new Vector3(0,-.2f,.09f)).localScale = new Vector3(.60f,.70f,.18f);
            for (int i = 0; i < 3; i++)
            {
                Solid("Znak kamienia", tablet, PrimitiveType.Sphere, iron, new Vector3(.26f+.12f*i,.12f-.12f*i,-.08f), new Vector3(.15f,.08f,.055f));
                Solid("Odcisk kamienia", tablet, PrimitiveType.Sphere, iron, new Vector3(-.46f+.46f*i,-.28f,.09f), new Vector3(.34f,.14f,.10f));
            }
        }

        void BuildFord()
        {
            var ford = Landmark("Bród", ForestStory.Ford, 0);
            Solid("Potok", ford, PrimitiveType.Cube, Paint("Woda", new Color(.19f,.45f,.49f), .48f),
                new Vector3(0,.05f,1.3f), new Vector3(15,.07f,3.8f));
            for (int i = 0; i < 3; i++)
                Solid("Płaski głaz", ford, PrimitiveType.Sphere, stone, new Vector3(.65f*i-.7f,.24f,1.4f*i-.38f),
                    new Vector3(1.5f,.77f,1.07f));
            fordBell = Bell("Dzwon w brodzie", ford, new Vector3(.09f,.38f,.44f), .92f);
            fordBell.localRotation = Quaternion.Euler(-14,0,-18);
        }

        void BuildPilgrims()
        {
            var cloth = Paint("Wełna", new Color(.26f,.19f,.15f));
            var wax = Paint("Wosk", new Color(.89f,.72f,.42f));
            for (int i = 0; i < pilgrims.Length; i++)
            {
                var person = pilgrims[i] = Group("Pielgrzym " + (i+1), transform, Vector3.zero);
                var body = Sculpture("Płaszcz", person, cloth, cloakShape, Vector3.zero);
                cloaks[i] = body.gameObject;
                Solid("Kaptur", body, PrimitiveType.Sphere, cloth, new Vector3(0,1.39f,0), new Vector3(.49f,.57f,.44f));
                Solid("Świeca", person, PrimitiveType.Cylinder, wax, new Vector3(.28f,1.05f,-.23f), new Vector3(.07f,.13f,.07f));
                Solid("Światło", person, PrimitiveType.Sphere, flame, new Vector3(.28f,1.25f,-.23f), new Vector3(.13f,.22f,.13f));
                var hand = Solid("Dłoń", body, PrimitiveType.Sphere, wood, new Vector3(.39f,1.19f,-.19f), new Vector3(.12f,.19f,.12f));
                if (i == 2) shelteringHand = hand;
            }
        }

        void BuildAudio()
        {
            effects = gameObject.AddComponent<AudioSource>();
            effects.playOnAwake = false;
            toll = Sound("Głos dzwonu", 235, 1.55f);
            tap = Sound("Metal o kamień", 620, .24f);
            step = Sound("Kroki", 68, .14f);
            wind = gameObject.AddComponent<AudioSource>();
            wind.playOnAwake = false;
            wind.loop = true;
            wind.clip = Sound("Wiatr w koronach", 0, 3f);
            wind.volume = .18f;
            wind.Play();
        }

        AudioClip Sound(string label, float pitch, float duration)
        {
            const int rate = 22050;
            var samples = new float[Mathf.RoundToInt(rate*duration)];
            float breeze = 0;
            var random = new System.Random(33);
            for (int i = 0; i < samples.Length; i++)
            {
                float time = (float)i / rate;
                if (pitch == 0)
                {
                    breeze = .97f*breeze + .03f*(float)(random.NextDouble()*2-1);
                    samples[i] = breeze * Mathf.Sin(Mathf.PI*time/duration);
                }
                else
                {
                    float phase = time * pitch * 2 * Mathf.PI;
                    samples[i] = Mathf.Min(time*180,1) * Mathf.Exp(-5*time/duration) *
                        (.46f*Mathf.Sin(phase) + .21f*Mathf.Sin(phase*2.39f) + .12f*Mathf.Sin(phase*3.1f));
                }
            }
            var clip = AudioClip.Create(label, samples.Length, 1, rate, false);
            clip.SetData(samples,0);
            generated.Add(clip);
            return clip;
        }

        public Vector3 FocusPoint(StoryStage target)
        {
            if (target == StoryStage.Tablet) return tablet.position;
            if (target == StoryStage.Bell) return fordBell.position + Vector3.up * .32f;
            if (target >= StoryStage.Finale)
                return ForestTrail.Position(ForestStory.Oak) + new Vector3(.1f, -.3f, 0);
            return oakBell.position + Vector3.up * .72f;
        }

        public void Apply(StoryStage next)
        {
            // Retain the lights' precise visible positions when the player silences the bell.
            if (next == StoryStage.Bell)
                bankApproach = bankTarget = 0;
            if (next == StoryStage.Return && stage != StoryStage.Bell)
                bankApproach = bankTarget = BankLimit;
            stage = next;
            bool hanging = next == StoryStage.Finale || next == StoryStage.Complete;
            oakBell.gameObject.SetActive(hanging);
            fordBell.gameObject.SetActive(next <= StoryStage.Bell);
            carriedBell.gameObject.SetActive(next == StoryStage.Return);
            rope.gameObject.SetActive(next == StoryStage.Hook);
            tablet.localRotation = Quaternion.Euler(0, next >= StoryStage.Bell ? 258f : 78f, 0);
            RenderSettings.fogDensity = next == StoryStage.Complete ? mist*.24f : mist;
            RingCount = 0;
            lastFootfall = 0;
            nextTap = clock;
            wind.volume = (next == StoryStage.Tablet || next == StoryStage.Bell) ? .06f : .18f;
            for (int i = 0; i < pilgrims.Length; i++)
            {
                pilgrims[i].gameObject.SetActive(next != StoryStage.Complete);
                cloaks[i].SetActive(false);
            }
            shelteringHand.gameObject.SetActive(false);
            if (next == StoryStage.Finale) AdvanceFinale(0);
            else PlaceWanderingLights();
        }

        void Update()
        {
            clock += Time.deltaTime;
            if (stage == StoryStage.Complete || stage == StoryStage.Finale) return;
            if (stage == StoryStage.Bell)
            {
                float proximity = Mathf.Clamp01(1 - Mathf.Abs(viewpoint.position.z - ForestStory.Ford)/42f);
                if (clock >= nextTap)
                {
                    nextTap = clock + 1.6f;
                    effects.PlayOneShot(tap, .06f+.32f*proximity);
                    bankTarget = Mathf.Min(BankLimit, bankTarget + .08f + .27f*proximity);
                }
                bankApproach = Mathf.MoveTowards(bankApproach, bankTarget, .62f*Time.deltaTime);
                clapper.localPosition = new Vector3(.14f*Mathf.Sin(clock*3),-.04f,0);
            }
            PlaceWanderingLights();
        }

        void PlaceWanderingLights()
        {
            for (int i = 0; i < pilgrims.Length; i++)
            {
                float phase = clock*.55f + i*.86f;
                float distance = ForestStory.Oak + 12f + i;
                float offset = 4.1f + Mathf.Sin(phase)*2f;
                if (stage == StoryStage.Tablet)
                    distance = ForestStory.Hut + 9f + i;
                if (stage == StoryStage.Bell || stage == StoryStage.Return)
                {
                    distance = ForestStory.Ford + 6.4f + i*.55f - bankApproach;
                    offset = 2.8f + i*.48f;
                }
                var path = ForestTrail.Position(distance);
                pilgrims[i].position = new Vector3(path.x+offset, .08f, distance);
            }
        }

        public bool AdvanceFinale(float elapsedSeconds)
        {
            int rings = Mathf.Clamp(1 + Mathf.FloorToInt(elapsedSeconds / 2), 1, 3);
            if (rings > RingCount) effects.PlayOneShot(toll,.8f);
            RingCount = rings;
            RenderSettings.fogDensity = Mathf.Lerp(mist, mist*.24f, Mathf.Clamp01(elapsedSeconds/1.6f));
            for (int i = 0; i < pilgrims.Length; i++)
            {
                // Each walker emerges beside the oak and crosses towards the village on their own peal.
                float progress = Mathf.Clamp01((elapsedSeconds - i * 2f) / 2f);
                float distance = ForestStory.Oak + Mathf.Lerp(1.7f, -.3f, progress)
                    - Mathf.Max(0, elapsedSeconds - (i+1)*2f) * 1.8f;
                Vector3 path = ForestTrail.Position(distance);
                pilgrims[i].position = new Vector3(path.x+.22f+i*.16f,.04f*Mathf.Abs(Mathf.Sin(progress*24)), distance);
                cloaks[i].SetActive(rings >= 2);
            }
            shelteringHand.gameObject.SetActive(rings == 3);
            int footfall = Mathf.FloorToInt(elapsedSeconds*2.4f);
            if (footfall > lastFootfall) effects.PlayOneShot(step,.22f);
            lastFootfall = footfall;
            return elapsedSeconds >= 6f;
        }

        void OnDestroy()
        {
            if (carriedBell != null) Destroy(carriedBell.gameObject);
            foreach (var asset in generated) Destroy(asset);
        }
    }
}
