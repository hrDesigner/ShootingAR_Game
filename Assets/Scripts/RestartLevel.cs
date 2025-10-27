using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;

public class RestartLevel : MonoBehaviour
{
    [Tooltip("Optional: Button to auto-hook (or hook manually in Inspector)")]
    public Button restartButton;

    [Tooltip("Optional: UI panel to show while restarting (loading screen)")]
    public GameObject loadingPanel;

    [Tooltip("Optional delay before reload (seconds)")]
    public float delayBeforeReload = 0.25f;

    bool isRestarting = false;

    void Start()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestartClicked);

        if (loadingPanel != null)
            loadingPanel.SetActive(false);
    }

    public void OnRestartClicked()
    {
        if (isRestarting) return;
        StartCoroutine(RestartCoroutine());
    }

    IEnumerator RestartCoroutine()
    {
        isRestarting = true;

        if (restartButton != null) restartButton.interactable = false;
        if (loadingPanel != null) loadingPanel.SetActive(true);

        // allow UI to update for one frame
        yield return null;

        // Reset AR session tracking if present (safe instance call)
        ARSession arSession = FindObjectOfType<ARSession>();
        if (arSession != null)
        {
            // call Reset() on the instance to avoid CS0120
            arSession.Reset();
            Debug.Log("ARSession.Reset() called on instance.");
        }
        else
        {
            Debug.Log("No ARSession found in scene to reset.");
        }

        if (delayBeforeReload > 0f)
            yield return new WaitForSeconds(delayBeforeReload);

        // reload current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // optional public helper so you can hook via OnClick() without a component reference
    public void RestartNowImmediate()
    {
        if (!isRestarting)
            StartCoroutine(RestartCoroutine());
    }
}
