using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    protected static T instance;
    public static T Instance => instance;
    [SerializeField] protected bool dontDestroyOnLoad;
    protected virtual void Awake()
    {
        if(instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = (this as T);
        if(dontDestroyOnLoad) DontDestroyOnLoad(gameObject);
    }
}
