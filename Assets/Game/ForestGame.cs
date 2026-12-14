using UnityEngine;
using UnityEngine.UIElements;

namespace Przetaina
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class ForestGame : MonoBehaviour
    {
        [SerializeField] Transform viewpoint;
        [SerializeField] string saveKey = "forest.trail.v1";
        VisualElement menu;
        VisualElement walk;
        Button load;
        float distance;
        bool walking;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            menu = root.Q("menu");
            walk = root.Q("walk");
            load = root.Q<Button>("load");
            root.Q<Button>("start").clicked += NewGame;
            load.clicked += LoadGame;
            root.Q<Button>("quit").clicked += Quit;
            root.Q<Button>("return").clicked += SaveAndReturn;
            ShowMenu();
        }

        void OnDisable()
        {
            var root = menu.parent;
            root.Q<Button>("start").clicked -= NewGame;
            load.clicked -= LoadGame;
            root.Q<Button>("quit").clicked -= Quit;
            root.Q<Button>("return").clicked -= SaveAndReturn;
        }

        void NewGame() => BeginWalk(0f);

        void LoadGame() => BeginWalk(PlayerPrefs.GetFloat(saveKey));

        void BeginWalk(float savedDistance)
        {
            distance = Mathf.Clamp(savedDistance, 0f, ForestTrail.Length);
            walking = true;
            menu.style.display = DisplayStyle.None;
            walk.style.display = DisplayStyle.Flex;
            PlaceCamera();
        }

        void ShowMenu()
        {
            walking = false;
            walk.style.display = DisplayStyle.None;
            menu.style.display = DisplayStyle.Flex;
            load.SetEnabled(PlayerPrefs.HasKey(saveKey));
            distance = 0f;
            PlaceCamera();
        }

        void Update()
        {
            if (!walking) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                SaveAndReturn();
                return;
            }
            distance = ForestTrail.Advance(distance, Input.GetAxisRaw("Vertical"), Time.deltaTime);
            PlaceCamera();
        }

        void PlaceCamera()
        {
            viewpoint.position = ForestTrail.Position(distance);
            viewpoint.LookAt(ForestTrail.Position(distance + 4f));
        }

        void SaveProgress()
        {
            if (!walking) return;
            PlayerPrefs.SetFloat(saveKey, distance);
            PlayerPrefs.Save();
        }

        void SaveAndReturn()
        {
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
