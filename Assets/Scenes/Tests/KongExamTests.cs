using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class KongExamTests
{
    private SceneSetup[] previousScenes;

    [SetUp]
    public void SetUp()
    {
        previousScenes = EditorSceneManager.GetSceneManagerSetup();
    }

    [TearDown]
    public void TearDown()
    {
        if (previousScenes != null &&
            previousScenes.Any(s => s.isLoaded) &&
            previousScenes.Count(s => s.isActive) == 1)
        {
            EditorSceneManager.RestoreSceneManagerSetup(previousScenes);
        }
    }

    private void OpenPreferences()
    {
        EditorSceneManager.OpenScene(
            "Assets/Scenes/preferences.unity",
            OpenSceneMode.Single);
    }

    private SerializedObject FindComponent(
        string objectName, string componentName)
    {
        GameObject target = GameObject.Find(objectName);
        Assert.IsNotNull(target, objectName + " is missing");

        Component component = target.GetComponents<Component>()
            .FirstOrDefault(c =>
                c != null && c.GetType().Name == componentName);

        Assert.IsNotNull(component, componentName + " is missing");
        return new SerializedObject(component);
    }

    [Test]
    public void BuildContainsAllFiveScenesWithIntroFirst()
    {
        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        Assert.AreEqual("Assets/Scenes/intro.unity", scenes[0]);

        foreach (string name in new[]
                 { "intro", "preferences", "Level1", "Level2", "exit" })
        {
            CollectionAssert.Contains(
                scenes, "Assets/Scenes/" + name + ".unity");
        }
    }

    [Test]
    public void BarrelSlidersHaveRequiredDefaults()
    {
        OpenPreferences();

        SerializedObject speed =
            FindComponent("SpeedSlider", "Slider");

        SerializedObject minimum =
            FindComponent("MinSlider", "Slider");

        SerializedObject maximum =
            FindComponent("MaxSlider", "Slider");

        Assert.AreEqual(
            1f, speed.FindProperty("m_Value").floatValue);

        Assert.AreEqual(
            2f, minimum.FindProperty("m_Value").floatValue);

        Assert.AreEqual(
            4f, maximum.FindProperty("m_Value").floatValue);
    }

    [Test]
    public void LivesDropdownDefaultsToThreeLives()
    {
        OpenPreferences();

        SerializedObject dropdown =
            FindComponent("LivesDropdown", "TMP_Dropdown");

        Assert.AreEqual(
            2, dropdown.FindProperty("m_Value").intValue);

        SerializedProperty options =
            dropdown.FindProperty("m_Options")
                    .FindPropertyRelative("m_Options");

        Assert.AreEqual(
            "3",
            options.GetArrayElementAtIndex(2)
                   .FindPropertyRelative("m_Text").stringValue);
    }

    [Test]
    public void MenuCanvasesUseFullHDScaling()
    {
        foreach (string name in new[]
                 { "intro", "preferences", "exit" })
        {
            EditorSceneManager.OpenScene(
                "Assets/Scenes/" + name + ".unity",
                OpenSceneMode.Single);

            SerializedObject scaler =
                FindComponent("Canvas", "CanvasScaler");

            Assert.AreEqual(
                1, scaler.FindProperty("m_UiScaleMode").enumValueIndex,
                name + " must use Scale With Screen Size");

            Assert.AreEqual(
                new Vector2(1920, 1080),
                scaler.FindProperty("m_ReferenceResolution").vector2Value,
                name + " must use Full HD");
        }
    }
}