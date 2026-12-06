using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// Title screen button that opens the level select scene.
public class TitleScreenMenu : MonoBehaviour
{
    [SerializeField] private Button _levelSelectButton;

    [SerializeField] private string _levelSelectSceneName = "Level Select";

    private void Awake()
    {
        if (_levelSelectButton != null)
        {
            _levelSelectButton.onClick.AddListener(LoadLevelSelect);
        }
    }

    public void LoadLevelSelect()
    {
        if (!Application.CanStreamedLevelBeLoaded(_levelSelectSceneName))
        {
            Debug.LogError($"Scene '{_levelSelectSceneName}' isn't in Build Settings or the name is misspelled.");
            return;
        }

        SceneManager.LoadScene(_levelSelectSceneName);
    }
}