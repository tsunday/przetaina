using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Przetaina.Tests
{
    public class MenuJourneyTests
    {
        const string SaveKey = "forest.trail.v1";
        const string StageKey = SaveKey + ".stage";
        bool hadDistance;
        bool hadStage;
        float previousDistance;
        int previousStage;
        float previousVolume;
        float previousTimeScale;

        [SetUp]
        public void SetUp()
        {
            hadDistance = PlayerPrefs.HasKey(SaveKey);
            hadStage = PlayerPrefs.HasKey(StageKey);
            previousDistance = PlayerPrefs.GetFloat(SaveKey);
            previousStage = PlayerPrefs.GetInt(StageKey);
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.DeleteKey(StageKey);
            previousVolume = AudioListener.volume;
            previousTimeScale = Time.timeScale;
            AudioListener.volume = 0f;
        }

        [TearDown]
        public void RestoreState()
        {
            if (hadDistance) PlayerPrefs.SetFloat(SaveKey, previousDistance);
            else PlayerPrefs.DeleteKey(SaveKey);
            if (hadStage) PlayerPrefs.SetInt(StageKey, previousStage);
            else PlayerPrefs.DeleteKey(StageKey);
            PlayerPrefs.Save();
            AudioListener.volume = previousVolume;
            Time.timeScale = previousTimeScale;
        }

        static VisualElement Root => Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
        static ForestGame Game => Object.FindFirstObjectByType<ForestGame>();
        static string Objective => Root.Q<Label>("objective").text;
        static string Prompt => Root.Q<Label>("prompt").text;

        static IEnumerator OpenMenu()
        {
            yield return SceneManager.LoadSceneAsync("Przetaina");
            yield return null;
            Assert.That(Root.Q("menu").resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
        }

        static void Press(string name)
        {
            var button = Root.Q<Button>(name);
            Assert.That(button.enabledInHierarchy, Is.True);
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }

        static void WalkTo(float position)
        {
            float delta = position - Camera.main.transform.position.z;
            Game.Move(Mathf.Sign(delta), Mathf.Abs(delta) / 4f);
            Assert.That(Camera.main.transform.position, Is.EqualTo(ForestTrail.Position(position)));
        }

        static void UseLandmark(float distance, string action, string nextObjective)
        {
            WalkTo(distance);
            Assert.That(Prompt, Does.Contain(action));
            Game.Interact();
            Assert.That(Objective, Does.Contain(nextObjective));
            string afterFirstPress = Objective;
            Game.Interact();
            Assert.That(Objective, Is.EqualTo(afterFirstPress));
        }

        static void CheckBell(bool atFord, bool carried, bool onHook)
        {
            Assert.That(GameObject.Find("Dzwon w brodzie") != null, Is.EqualTo(atFord));
            Assert.That(GameObject.Find("Dzwon w dłoni") != null, Is.EqualTo(carried));
            Assert.That(GameObject.Find("Dzwon na haku") != null, Is.EqualTo(onHook));
        }

        static void CollectBell()
        {
            UseLandmark(ForestStory.Oak, "Obejrzyj hak", "Dotrzyj do szałasu");
            UseLandmark(ForestStory.Hut, "Odczytaj znaki", "Odszukaj dzwon przy brodzie");
            CheckBell(true, false, false);
            UseLandmark(ForestStory.Ford, "Podnieś dzwon", "Wróć do dębu z dzwonem");
            CheckBell(false, true, false);
            Assert.That(Objective, Does.Contain("S / ↓"));
            Assert.That(Camera.main.transform.forward.z, Is.LessThan(0f));
        }

        [UnityTest]
        public IEnumerator SkippedCluesCanBeFoundOnTheWayBack()
        {
            yield return OpenMenu();
            Assert.That(Root.Q<Button>("load").enabledSelf, Is.False);
            Press("start");
            string firstObjective = Objective;
            WalkTo(ForestStory.Ford);
            Game.Interact();
            Assert.That(Objective, Is.EqualTo(firstObjective));
            WalkTo(ForestStory.Hut);
            Game.Interact();
            Assert.That(Objective, Is.EqualTo(firstObjective));
            UseLandmark(ForestStory.Oak, "Obejrzyj hak", "Dotrzyj do szałasu");
            Press("return");
        }

        [UnityTest]
        public IEnumerator LegacySaveRestoresPositionAndStartsAtTheOak()
        {
            PlayerPrefs.SetFloat(SaveKey, 32f);
            yield return OpenMenu();
            Press("start");
            Assert.That(Camera.main.transform.position, Is.EqualTo(ForestTrail.Position(0f)));
            string initialGoal = Objective;
            Assert.That(PlayerPrefs.GetFloat(SaveKey), Is.EqualTo(32f));
            yield return OpenMenu();
            Press("load");
            Assert.That(Camera.main.transform.position, Is.EqualTo(ForestTrail.Position(32f)));
            Assert.That(Objective, Is.EqualTo(initialGoal));
            UseLandmark(ForestStory.Oak, "Obejrzyj hak", "Dotrzyj do szałasu");
            Press("return");
        }

        [UnityTest]
        public IEnumerator CandleLightsApproachTheFordAndStopWhenTheBellIsLifted()
        {
            yield return OpenMenu();
            Press("start");
            UseLandmark(ForestStory.Oak, "Obejrzyj hak", "Dotrzyj do szałasu");
            UseLandmark(ForestStory.Hut, "Odczytaj znaki", "Odszukaj dzwon przy brodzie");
            WalkTo(ForestStory.Ford);
            var pilgrim = GameObject.Find("Pielgrzym 3").transform;
            float beforeSignal = pilgrim.position.z;
            yield return new WaitForSeconds(.5f);
            Assert.That(pilgrim.position.z, Is.LessThan(beforeSignal));
            Vector3 atPickup = pilgrim.position;
            Game.Interact();
            yield return new WaitForSeconds(.5f);
            Assert.That(pilgrim.position, Is.EqualTo(atPickup));
            Press("return");
        }

        [UnityTest]
        public IEnumerator BothSaveControlsRestoreTheReturnJourney()
        {
            yield return OpenMenu();
            Press("start");
            CollectBell();
            foreach (bool escape in new[] { false, true })
            {
                float distance = escape ? 33f : 65f;
                WalkTo(distance);
                if (escape) Game.HandleEscape();
                else Press("return");
                Assert.That(Root.Q<Button>("load").enabledSelf, Is.True);
                yield return OpenMenu();
                Press("load");
                Assert.That(Camera.main.transform.position, Is.EqualTo(ForestTrail.Position(distance)));
                Assert.That(Camera.main.transform.forward.z, Is.LessThan(0f));
                Assert.That(Objective, Does.Contain("Wróć do dębu z dzwonem"));
                CheckBell(false, true, false);
            }
            Press("return");
        }

        [UnityTest]
        public IEnumerator InterruptedFinaleCanBeReplayedAndCompletionPersists()
        {
            yield return OpenMenu();
            Press("start");
            CollectBell();
            WalkTo(ForestStory.Oak);
            Assert.That(Prompt, Does.Contain("Zawieś dzwon i zadzwoń"));
            Game.Interact();
            CheckBell(false, false, true);
            Game.HandleEscape();
            yield return OpenMenu();
            Press("load");
            Assert.That(Prompt, Does.Contain("Zawieś dzwon i zadzwoń"));
            Game.Interact();
            Game.Interact();
            yield return null;
            Assert.That(Root.Q("ending").resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            Time.timeScale = 2f;
            var world = Game.GetComponent<StoryWorld>();
            var lastPilgrim = GameObject.Find("Pielgrzym 3").transform;
            bool[] observedRing = new bool[4];
            bool crossed = false;
            float deadline = Time.realtimeSinceStartup + 25f;
            while (Root.Q("ending").style.display.value == DisplayStyle.None && Time.realtimeSinceStartup < deadline)
            {
                observedRing[world.RingCount] = true;
                if (lastPilgrim.position.z < ForestStory.Oak && world.RingCount == 3)
                    crossed = true;
                yield return null;
            }
            Assert.That(observedRing[1] && observedRing[2] && observedRing[3], Is.True,
                "The three distinct bell signals must precede the ending.");
            Assert.That(crossed, Is.True, "The third pilgrim must pass the oak before the ending.");
            Assert.That(Root.Q("ending").style.display.value, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(PlayerPrefs.GetInt(StageKey), Is.EqualTo((int)StoryStage.Complete));
            Press("finish");
            yield return OpenMenu();
            Press("load");
            yield return null;
            Assert.That(Root.Q("ending").resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
            CheckBell(false, false, true);
            Press("finish");
            Press("start");
            CheckBell(true, false, false);
            Assert.That(Camera.main.transform.position, Is.EqualTo(ForestTrail.Position(0f)));
            Assert.That(Camera.main.transform.forward.z, Is.GreaterThan(0f));
            Assert.That(PlayerPrefs.GetInt(StageKey), Is.EqualTo((int)StoryStage.Complete));
            UseLandmark(ForestStory.Oak, "Obejrzyj hak", "Dotrzyj do szałasu");
            Press("return");
        }

        [UnityTest]
        public IEnumerator ClosingApplicationSavesActiveWalk()
        {
            yield return OpenMenu();
            Press("start");
            UseLandmark(ForestStory.Oak, "Obejrzyj hak", "Dotrzyj do szałasu");
            WalkTo(25f);
            Game.SendMessage("OnApplicationQuit");
            yield return OpenMenu();
            Press("load");
            Assert.That(Camera.main.transform.position, Is.EqualTo(ForestTrail.Position(25f)));
            Assert.That(Objective, Does.Contain("Dotrzyj do szałasu"));
            Press("return");
        }
    }
}
