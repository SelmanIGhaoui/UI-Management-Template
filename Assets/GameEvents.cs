using UnityEngine;
using System;

public class GameEvents : MonoBehaviour
{
    public static GameEvents Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }


    public event Action<int, int> OnPlayerDamaged;

    public void PlayerDamaged(int hp, int maxHp)
    {
        OnPlayerDamaged?.Invoke(hp, maxHp);
    }

}
