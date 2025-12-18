using System.Collections;
using UnityEngine;

public abstract class BasePanel : MonoBehaviour
{
    

    protected CanvasGroup group;
    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        MenuManager.Instance.AddPanel(this);
        gameObject.SetActive(false);
    }

    private void Start()
    {
        
    }

    private void Update()
    {

    }

    public virtual void Show()
    {
        //Other logic needed to open a panel
        gameObject.SetActive(true);
        FadeIn(0.5f);
    }

    public virtual void Hide()
    {
        //Other logic needed to close a panel
        FadeOut(0.5f);
    }

    protected void SetAlpha(float alpha)
    {
        group.alpha = alpha;
    }

    protected void FadeIn(float duration)
    {
        StartCoroutine(FadeRoutine(0, 1, duration));
    }

    protected void FadeOut(float duration)
    {
        StartCoroutine(FadeRoutine(1, 0, duration));
    }


    private IEnumerator ExampleRoutine()
    {
        Debug.Log("Start");

        yield return new WaitForSeconds(3f);

        Debug.Log("Finish");
    }




    private IEnumerator FadeRoutine(float startAlpha, float endAlpha, float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            SetAlpha(newAlpha);

            yield return new WaitForEndOfFrame();
        }

        SetAlpha(endAlpha);

        if (endAlpha == 0)
        {
            gameObject.SetActive(false);
        }

    }


}
