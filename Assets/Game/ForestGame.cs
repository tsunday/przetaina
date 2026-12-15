using UnityEngine;
using UnityEngine.UIElements;

namespace Przetaina
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class ForestGame : MonoBehaviour
    {
        [SerializeField] Transform viewpoint;
        [SerializeField] string saveKey = "forest.trail.v1";

        static readonly string[] Goals = {
            "Obejrzyj hak na dębie drogowym",
            "Dotrzyj do szałasu",
            "Odszukaj dzwon przy brodzie",
            "Wróć do dębu z dzwonem · S / ↓"
        };
        static readonly string[] Actions = {
            "Obejrzyj hak", "Odczytaj znaki", "Podnieś dzwon", "Zawieś dzwon i zadzwoń"
        };
        static readonly string[] FinaleCaptions = {
            "Dzwon wisi na haku.",
            "Pierwsze uderzenie. Mgła się rozstępuje.",
            "Drugie uderzenie. Z mgły wychodzą wędrowcy.",
            "Trzecie uderzenie. Ostatni pielgrzym osłania świecę."
        };

        VisualElement root, menu, walk, ending;
        Label objective, prompt, caption;
        Button load;
        StoryWorld world;
        StoryStage stage;
        bool walking;
        float distance, finaleElapsed;
        int previousRingCount;

        void OnEnable()
        {
            if (world == null)
            {
                world = gameObject.AddComponent<StoryWorld>();
                world.Initialize(viewpoint);
            }
            root = GetComponent<UIDocument>().rootVisualElement;
            menu = root.Q("menu");
            walk = root.Q("walk");
            ending = root.Q("ending");
            objective = root.Q<Label>("objective");
            prompt = root.Q<Label>("prompt");
            caption = root.Q<Label>("caption");
            load = root.Q<Button>("load");
            root.Q<Button>("start").clicked += NewGame;
            load.clicked += LoadGame;
            root.Q<Button>("quit").clicked += Quit;
            root.Q<Button>("return").clicked += SaveAndReturn;
            root.Q<Button>("finish").clicked += ShowMenu;
            ShowMenu();
        }

        void OnDisable()
        {
            root.Q<Button>("start").clicked -= NewGame;
            load.clicked -= LoadGame;
            root.Q<Button>("quit").clicked -= Quit;
            root.Q<Button>("return").clicked -= SaveAndReturn;
            root.Q<Button>("finish").clicked -= ShowMenu;
        }

        void NewGame() => BeginWalk(0f, StoryStage.Hook);

        void LoadGame()
        {
            var savedStage = (StoryStage)PlayerPrefs.GetInt(saveKey + ".stage");
            if (savedStage < StoryStage.Hook || savedStage > StoryStage.Complete) savedStage = StoryStage.Hook;
            if (savedStage == StoryStage.Finale) savedStage = StoryStage.Return;
            BeginWalk(PlayerPrefs.GetFloat(saveKey), savedStage);
        }

        void BeginWalk(float savedDistance, StoryStage savedStage)
        {
            distance = Mathf.Clamp(savedDistance, 0f, ForestTrail.Length);
            stage = savedStage;
            walking = true;
            menu.style.display = DisplayStyle.None;
            walk.style.display = DisplayStyle.Flex;
            walk.RemoveFromClassList("finale");
            caption.text = "";
            world.Apply(stage);
            PlaceCamera();
            if (stage == StoryStage.Complete) ShowEnding();
            else RefreshObjective();
        }

        void ShowMenu()
        {
            walking = false;
            walk.style.display = DisplayStyle.None;
            ending.style.display = DisplayStyle.None;
            menu.style.display = DisplayStyle.Flex;
            load.SetEnabled(PlayerPrefs.HasKey(saveKey));
            distance = 0f;
            stage = StoryStage.Hook;
            world.Apply(stage);
            PlaceCamera();
        }

        void Update()
        {
            if (!walking) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                HandleEscape();
                return;
            }
            if (stage == StoryStage.Finale)
            {
                finaleElapsed += Time.deltaTime;
                bool arrived = world.AdvanceFinale(finaleElapsed);
                if (world.RingCount != previousRingCount)
                {
                    previousRingCount = world.RingCount;
                    caption.text = FinaleCaptions[previousRingCount];
                }
                if (arrived)
                {
                    stage = StoryStage.Complete;
                    world.Apply(stage);
                    SaveProgress();
                    ShowEnding();
                }
                return;
            }
            Move(Input.GetAxisRaw("Vertical"), Time.deltaTime);
            if (Input.GetKeyDown(KeyCode.E)) Interact();
        }

        public void Move(float input, float seconds)
        {
            if (!walking || stage >= StoryStage.Finale || input == 0f) return;
            distance = ForestTrail.Advance(distance, input, seconds);
            PlaceCamera();
            RefreshObjective();
        }

        public void Interact()
        {
            if (!walking) return;
            var next = ForestStory.Next(stage, distance);
            if (stage == next) return;
            stage = next;
            world.Apply(stage);
            switch (stage)
            {
                case StoryStage.Tablet:
                    caption.text = "Na sznurze została sadza. Węglarz był tu po burzy. Jego szałas stoi dalej przy trakcie.";
                    break;
                case StoryStage.Bell:
                    caption.text = "Pęknięta gałąź, dzwon i trzy kamienie. Na odwrocie tabliczki widać odcisk dzwonu między głazami.";
                    break;
                case StoryStage.Return:
                    caption.text = "Dzwon milknie. Trzy światła zatrzymują się nad wodą.";
                    break;
                case StoryStage.Finale:
                    walk.AddToClassList("finale");
                    distance = ForestStory.Oak + 3.5f;
                    finaleElapsed = 0f;
                    previousRingCount = 0;
                    caption.text = FinaleCaptions[0];
                    break;
            }
            PlaceCamera();
            RefreshObjective();
        }

        void RefreshObjective()
        {
            if (stage == StoryStage.Finale)
            {
                objective.text = "Zaczekaj na pielgrzymów";
                prompt.text = "";
                return;
            }
            var index = (int)stage;
            objective.text = Goals[index];
            if (ForestStory.Next(stage, distance) != stage)
                prompt.text = "E — " + Actions[index];
            else
                prompt.text = distance > ForestStory.Destination(stage) ? "Ku wsi · S / ↓" : "W głąb lasu · W / ↑";
        }

        void PlaceCamera()
        {
            viewpoint.position = ForestTrail.Position(distance);
            float direction = stage >= StoryStage.Return ? -1f : 1f;
            Vector3 ahead = ForestTrail.Position(distance + direction * 4f);
            var focusStage = stage;
            if (stage == StoryStage.Tablet && Mathf.Abs(distance - ForestStory.Oak) < 9f)
                focusStage = StoryStage.Hook;
            if (stage == StoryStage.Bell && Mathf.Abs(distance - ForestStory.Hut) < 9f)
                focusStage = StoryStage.Tablet;
            float proximity = Mathf.Abs(distance - ForestStory.Destination(focusStage));
            float focus = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(ForestStory.Reach, 9f, proximity));
            viewpoint.LookAt(Vector3.Lerp(ahead, world.FocusPoint(focusStage), focus));
        }

        void ShowEnding()
        {
            walking = false;
            walk.style.display = DisplayStyle.None;
            ending.style.display = DisplayStyle.Flex;
        }

        void SaveProgress()
        {
            if (!walking) return;
            PlayerPrefs.SetFloat(saveKey, distance);
            var checkpoint = stage == StoryStage.Finale ? StoryStage.Return : stage;
            PlayerPrefs.SetInt(saveKey + ".stage", (int)checkpoint);
            PlayerPrefs.Save();
        }

        public void HandleEscape() => SaveAndReturn();

        void SaveAndReturn()
        {
            if (!walking) return;
            SaveProgress();
            ShowMenu();
        }

        void OnApplicationQuit() => SaveProgress();

        void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
