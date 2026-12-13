using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuHandler : MonoBehaviour
{
    [SerializeField] GameObject[] openOnly;
    [SerializeField] GameObject[] closeOnly;

    [SerializeField] AudioSource src;
    [SerializeField] AudioClip[] open, close, play;

    [SerializeField] Transform hinge;
    [SerializeField] float rotateTime = 0.14f;

    public void Play()
    {
        SceneManager.LoadSceneAsync("Main Scene");
    }

    public void OpenBox()
    {
        src.PlayOneShot(open[Random.Range(0, open.Length)]);
        StartCoroutine(RotateHinge(-90f, 90f, openOnly));

        foreach (var obj in closeOnly) obj.SetActive(false);
    }

    public void CloseBox()
    {
        src.PlayOneShot(close[Random.Range(0, close.Length)]);
        StartCoroutine(RotateHinge(90f, -90f, closeOnly));

        foreach (var obj in openOnly) obj.SetActive(false);
    }

    IEnumerator RotateHinge(float start, float end, GameObject[] enableAtEnd = null)
    {
        float timer = 0f;
        while (timer < rotateTime)
        {
            yield return null;
            timer += Time.deltaTime;

            var t = timer / rotateTime;
            hinge.localEulerAngles = new(Mathf.LerpAngle(start, end, t), 90f, -90f);
        }

        foreach (var obj in enableAtEnd) obj.SetActive(true);
    }
}
