using UnityEngine;
using UnityEngine.SceneManagement;

public class DynamicButtonHandler : MonoBehaviour
{
    // The name of the scene to load (shown as dropdown in Inspector)
    [SerializeField, SceneDropdown]
    private string sceneToLoad;

    // Link this to the Button's OnClick event
    public void OnButtonClicked()
    {
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogWarning("Scene name is not set for this button!");
        }
    }
}

// Custom attribute for marking scene fields
public class SceneDropdownAttribute : PropertyAttribute { }
