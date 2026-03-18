using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScreenFader : MonoBehaviour
{
    [SerializeField] private Image fadeImage;

    public IEnumerator FadeToBlack(float duration)
    {
        fadeImage.gameObject.SetActive(true);
        float timer = 0f;
        while (timer < duration)
        {
            float alpha = Mathf.Lerp(0, 1, timer / duration);
            fadeImage.color = new Color(0, 0, 0, alpha);
            timer += Time.deltaTime;
            yield return null;
        }
        fadeImage.color = new Color(0, 0, 0, 1);
    }
}