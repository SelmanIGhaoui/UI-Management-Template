using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HPBarScript : MonoBehaviour
{
    [SerializeField] private Gradient healthGradient;
    private Image hpImage;
    private void Start()
    {
        hpImage = GetComponent<Image>();

        GameEvents.Instance.OnPlayerDamaged += SetHealthUI;
    }

    private void SetHealthUI(int newHealth, int maxHP)
    {
        float newHealthBar = (float)newHealth / (float)maxHP;
        StartCoroutine(LerpHealthRoutine(hpImage.fillAmount, newHealthBar, 0.5f));
    }

    private void SetHealth(float newHP)
    {
        hpImage.fillAmount = newHP;
        hpImage.color = healthGradient.Evaluate(newHP);
    }

    private IEnumerator LerpHealthRoutine(float startHealth, float endHealth, float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float newHealth = Mathf.Lerp(startHealth, endHealth, timer / duration);
            SetHealth(newHealth);

            yield return new WaitForEndOfFrame();
        }

        SetHealth(endHealth);

    }
}
