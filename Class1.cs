using system;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButtonHandler : MonoBehaviour
{
    // This method should be linked to the PlayButton's OnClick event in the Inspector
    public void OnPlayButtonClicked()
    {
        // Load the MenuScene
        SceneManager.LoadScene("SettingScene");
    }
}