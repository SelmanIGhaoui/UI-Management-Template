using UnityEngine;

public abstract class BasePanel : MonoBehaviour
{
    private void Awake()
    {
        MenuManager.Instance.AddPanel(this);
        Hide();
    }
    public virtual void Show()
    {
        //Other logic needed to open a panel
        gameObject.SetActive(true);
    }

    public virtual void Hide()
    {
        //Other logic needed to close a panel
        gameObject.SetActive(false);
    }
}
