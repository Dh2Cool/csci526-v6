using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class FlagTransition : MonoBehaviour
{
    [SerializeField] private GameObject idleFlag;
    [SerializeField] private GameObject activeFlag;
    [SerializeField] private string sceneToLoad;
    [SerializeField] private float delayBeforeLoad = 1.0f;

    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;

        if (other.CompareTag("Player"))
        {
            activated = true;

            idleFlag.SetActive(false);
            activeFlag.SetActive(true);

            StartCoroutine(LoadSceneAfterDelay());
        }
    }

    private IEnumerator LoadSceneAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeLoad);
        SceneManager.LoadScene(sceneToLoad);
    }
}