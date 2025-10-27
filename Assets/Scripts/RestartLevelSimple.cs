using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartLevelSimple : MonoBehaviour
{
    // Make sure this method is public and parameterless
    public void RestartNow()
    {
        // optional debug line to confirm it ran in editor
        Debug.Log("RestartNow called");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
