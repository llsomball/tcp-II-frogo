using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class FadeController : MonoBehaviour
{
    public Image fadeImage;

    public float fadeDuration = 1f;

    public IEnumerator FadeToScene(string sceneName)
    {
        float tempo = 0f;

        Color cor = fadeImage.color;

        while (tempo < fadeDuration)
        {
            tempo += Time.deltaTime;

            cor.a = Mathf.Lerp(0f, 1f, tempo / fadeDuration);

            fadeImage.color = cor;

            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }
}