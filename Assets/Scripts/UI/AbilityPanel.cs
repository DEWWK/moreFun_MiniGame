using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AbilityPanel : MonoBehaviour
{
    public TextMeshProUGUI abilityNameText;
    public Image progressBar;

    public void Setup(string name, Color color, float duration)
    {
        abilityNameText.text = name;
        abilityNameText.color = color;
        progressBar.color = color;
        StartCoroutine(UpdateProgress(duration));
    }

    IEnumerator UpdateProgress(float duration)
    {
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float fillAmount = 1 - (timer / duration);
            progressBar.fillAmount = fillAmount;
            yield return null;
        }

        Destroy(gameObject);
    }
}