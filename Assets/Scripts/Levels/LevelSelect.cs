using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// Builds a level select screen from the scenes in Build Settings.
/// One button is created for each scene from _firstLevelBuildIndex onward.
public class LevelSelectMenu : MonoBehaviour
{
    public const string UnlockedLevelKey = "UnlockedLevel";

    [Header("UI")]
    [SerializeField] private Transform _buttonContainer;

    [SerializeField] private Button _levelButtonPrefab;

    [Header("Scenes")]
    [SerializeField] private int _firstLevelBuildIndex = 1;

    [SerializeField] private bool _showSceneNames = true;

    [Header("Progression")]
    [SerializeField] private bool _lockUnreachedLevels = false;

    public int LevelCount { get; private set; }

    private void Start()
    {
        BuildButtons();
    }

    private void BuildButtons()
    {
        int sceneCount = SceneManager.sceneCountInBuildSettings;
        int highestUnlocked = PlayerPrefs.GetInt(UnlockedLevelKey, _firstLevelBuildIndex);
        LevelCount = 0;

        for (int buildIndex = _firstLevelBuildIndex; buildIndex < sceneCount; buildIndex++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(buildIndex);
            string sceneName = Path.GetFileNameWithoutExtension(scenePath);
            int levelNumber = buildIndex - _firstLevelBuildIndex + 1;

            Button button = Instantiate(_levelButtonPrefab, _buttonContainer);
            button.name = $"LevelButton_{sceneName}";

            TMP_Text label = button.GetComponentInChildren<TMP_Text>();
            if (label != null)
            {
                label.text = _showSceneNames ? sceneName : $"Level {levelNumber}";
            }

            bool isUnlocked = !_lockUnreachedLevels || buildIndex <= highestUnlocked;
            button.interactable = isUnlocked;

            int targetIndex = buildIndex;
            button.onClick.AddListener(() => LoadLevel(targetIndex));

            LevelCount++;
        }
    }

    public void LoadLevel(int buildIndex)
    {
        SceneManager.LoadScene(buildIndex);
    }

    /// Call this when the player beats a level to unlock the next one.
    public static void UnlockNextLevel()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        int currentUnlocked = PlayerPrefs.GetInt(UnlockedLevelKey, 0);

        if (nextIndex > currentUnlocked)
        {
            PlayerPrefs.SetInt(UnlockedLevelKey, nextIndex);
            PlayerPrefs.Save();
        }
    }
}