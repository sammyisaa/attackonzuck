using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BloodSplatterUI : MonoBehaviour
{
    public static BloodSplatterUI Instance { get; private set; }

    [SerializeField] private Image bloodImage;
    [SerializeField] private float fadeDuration = 2f;
    [SerializeField] private float maxAlpha = 0.8f;

    private Coroutine fadeCoroutine;

    private void Awake()
    {
        Instance = this;

        if (bloodImage == null)
            bloodImage = GetComponent<Image>();

        SetAlpha(0f);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void ShowSplatter()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeSplatter());
    }

    private IEnumerator FadeSplatter()
    {
        SetAlpha(maxAlpha);

        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            SetAlpha(Mathf.Lerp(maxAlpha, 0f, elapsedTime / fadeDuration));

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        SetAlpha(0f);
        fadeCoroutine = null;
    }

    private void SetAlpha(float alpha)
    {
        Color color = bloodImage.color;
        color.a = alpha;
        bloodImage.color = color;
    }
}