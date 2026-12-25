using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadingStairController : MonoBehaviour {

    private Renderer render = null;

    /// <summary>
    /// Scaling up the stair and fading it out
    /// </summary>
    /// <param name="color"></param>
    /// <param name="scaleFactor"></param>
    public void FadingGround(float scaleFactor)
    {
        if (render == null)
            render = GetComponent<Renderer>();
        transform.localScale = Vector3.one;
        StartCoroutine(Fading(scaleFactor));
    }
    IEnumerator Fading(float scaleFactor)
    {
        Vector3 startScale = transform.localScale;
        Vector3 endScale = new Vector3(startScale.x * scaleFactor, 0, startScale.z * scaleFactor);
        Color startColor = render.material.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0);
        float t = 0;
        while (t < GameManager.Instance.StairFadingTime)
        {
            t += Time.deltaTime;
            float factor = t / GameManager.Instance.StairFadingTime;
            transform.localScale = Vector3.Lerp(startScale, endScale, factor);
            render.material.color = Color.Lerp(startColor, endColor, factor);
            yield return null;
        }
        gameObject.SetActive(false);
        render.material.color = startColor;
    }
}
