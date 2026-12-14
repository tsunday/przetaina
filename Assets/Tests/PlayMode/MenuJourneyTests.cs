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
        bool hadSave;
        float previousDistance;

        [SetUp]
        public void SetUp()
        {
            hadSave = PlayerPrefs.HasKey(SaveKey);
            previousDistance = PlayerPrefs.GetFloat(SaveKey);
            PlayerPrefs.DeleteKey(SaveKey);
        }

        [TearDown]
        public void RestoreSave()
        {
            if (hadSave) PlayerPrefs.SetFloat(SaveKey, previousDistance);
            else PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
        }

        static VisualElement Root => Object.FindFirstObjectByType<UIDocument>().rootVisualElement;

        static void Press(string name)
        {
            var button = Root.Q<Button>(name);
            Assert.That(button.enabledInHierarchy, Is.True);
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }

        [UnityTest]
        public IEnumerator NewGameEnablesSavingAndLoading()
        {
            yield return SceneManager.LoadSceneAsync("Przetaina");
            yield return null;
            Assert.That(Root.Q<Button>("load").enabledSelf, Is.False);
            Press("start");
            yield return null;
            Assert.That(Root.Q("menu").resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            Press("return");
            Assert.That(PlayerPrefs.GetFloat(SaveKey, -1f), Is.EqualTo(0f));
            Assert.That(Root.Q<Button>("load").enabledSelf, Is.True);
        }

        [UnityTest]
        public IEnumerator SavedWalkSurvivesSceneReloadAndNewGameRestartsAtTrailhead()
        {
            PlayerPrefs.SetFloat(SaveKey, 32f);
            yield return SceneManager.LoadSceneAsync("Przetaina");
            yield return null;
            Press("load");
            yield return null;
            Assert.That(Camera.main.transform.position, Is.EqualTo(ForestTrail.Position(32f)));
            Press("return");
            yield return SceneManager.LoadSceneAsync("Przetaina");
            yield return null;
            Press("load");
            Assert.That(Camera.main.transform.position, Is.EqualTo(ForestTrail.Position(32f)));
            Press("return");
            Press("start");
            Assert.That(Camera.main.transform.position, Is.EqualTo(ForestTrail.Position(0f)));
            Press("return");
        }
    }
}
