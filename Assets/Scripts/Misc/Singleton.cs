using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    //Creates a static instance of the class
    private static T instance;
    //Creates a property for the instance of the class to be accessed by other classes
    public static T Instance => instance;

    [SerializeField]private bool persistBetweenScenes = false;

    protected virtual void Awake()
    {
        //If the instance is not null and the game object is not null
        if (instance != null && instance != this)
        {
            //Destroy the game object
            Destroy(gameObject);
            return;
        }
        
        instance = (T)this;

        if(persistBetweenScenes)
        {
            if(transform.parent == null)
            {
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Debug.LogWarning($"{typeof(T).Name} must be root " + "GameObject to persist between scenes.", this);
            }
        }
    }

    protected virtual void OnDestroy()
    {
        if(instance == this)
        {
            instance = null;
        }
    }
}
