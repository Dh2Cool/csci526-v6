using UnityEngine;
using System.Collections;

public class SimpleFruitCutscene : MonoBehaviour
{
    public Transform cameraTarget;
    public GameObject jailDoor;
    public Transform fruit;
    public float cameraMoveSpeed = 2f;

    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
        gameObject.SetActive(false);
    }

    public void PlayCutscene()
    {
        gameObject.SetActive(true);
        StartCoroutine(CutsceneSequence());
    }

    IEnumerator CutsceneSequence()
    {
        // Disable player movement
        FindObjectOfType<PlayerController>().SetActiveState(false);

        // Move camera to jail
        while (Vector3.Distance(mainCam.transform.position, cameraTarget.position) > 0.1f)
        {
            mainCam.transform.position = Vector3.Lerp(
                mainCam.transform.position,
                cameraTarget.position,
                Time.deltaTime * cameraMoveSpeed
            );
            yield return null;
        }

        yield return new WaitForSeconds(1f);

        // Open jail door
        jailDoor.transform.Rotate(0, 0, -90);
        yield return new WaitForSeconds(1f);

        // Float fruit upward
        float t = 0;
        while (t < 2f)
        {
            fruit.position += Vector3.up * Time.deltaTime * 2f;
            t += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(1f);

        Debug.Log("Cutscene Finished");
    }
}
