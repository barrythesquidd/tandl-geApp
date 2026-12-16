using UnityEngine;
using UnityEngine.SceneManagement;

public class menuSwitching : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject objectToToggle;
    [SerializeField] private string enabledAnimation = "Enabled";
    [SerializeField] private string disabledAnimation = "Disabled";

    object toggle;

    public void LoadScene(Object scene)
    {
        SceneManager.LoadScene(scene.name);
    }
    public void LoadScene(int sceneID)
    {
        SceneManager.LoadScene(sceneID);
    }
    public void Enable()
    {
        if (objectToToggle != null)
        {
            objectToToggle.SetActive(true);
        }

        PlayAnimation(enabledAnimation);
    }

    public void OpenURL()
    {
        Application.OpenURL("https://ringsted.dk/da/borger/boern-unge-familie/den-kommunale-tandpleje");
        Debug.Log("is this working?");
    }

    public void Disable()
    {
        PlayAnimation(disabledAnimation);

        if (objectToToggle != null)
        {
            objectToToggle.SetActive(false);
        }
    }

    private void PlayAnimation(string animationName)
    {
        if (animator != null && !string.IsNullOrEmpty(animationName))
        {
            animator.Play(animationName);
        }
    }
}
