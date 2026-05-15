using UnityEngine;
using System;
[DefaultExecutionOrder(-100)]
public class CoinManager : MonoBehaviour
{
    private static CoinManager _instance;
    private static CoinManager Instance{ get{ return _instance;}}
    public static Action OnAddPoints;
    [SerializeField] private float _amount;
    public static float Amount => _instance != null ? _instance._amount : 0f;
    private void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    
    public static void AddAmount(float amount)
    {
        if (_instance != null)
        {
            Instance.AddAmountInternal(amount);
            OnAddPoints?.Invoke();
        }
        else
        {
            Debug.Log("No es ");
        }
    }
    private void AddAmountInternal(float amount)
    {
        _amount += amount;
    }
}
