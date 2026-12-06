
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class VNSceneTransition : MonoBehaviour
{
    public static VNSceneTransition Instance;

    public Image fadeImage;

    public float fadeDuration = 1f;

    private bool transitioning;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        StartCoroutine(FadeIn());
    }

    public void LoadScene(string sceneName)
    {
        if (!transitioning)
        {
            StartCoroutine(Transition(sceneName));
        }
    }

    IEnumerator Transition(string sceneName)
    {
        transitioning = true;

        SetPlayerControllerEnabled(false);

        yield return FadeOut();

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(sceneName);

        while (!operation.isDone)
        {
            yield return null;
        }

        yield return FadeIn();

        SetPlayerControllerEnabled(true);

        transitioning = false;
    }

    IEnumerator FadeOut()
    {
        float timer = 0;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            float alpha = Mathf.Clamp01(timer / fadeDuration);

            SetAlpha(alpha);

            yield return null;
        }

        SetAlpha(1);
    }

    IEnumerator FadeIn()
    {
        float timer = 0;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            float alpha = 1 -
                Mathf.Clamp01(timer / fadeDuration);

            SetAlpha(alpha);

            yield return null;
        }

        SetAlpha(0);
    }

    void SetAlpha(float alpha)
    {
        if (fadeImage == null) return;

        Color color = fadeImage.color;
        color.a = alpha;
        fadeImage.color = color;
    }

    void SetPlayerControllerEnabled(bool enabled)
    {
        PlayerController playerController = FindAnyObjectByType<PlayerController>();
        if (playerController != null)
        {
            playerController.enabled = enabled;
        }
    }
}
