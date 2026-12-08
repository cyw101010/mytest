using System.Collections.Generic;
using UnityEngine;

public class AnimationEventReceiver : MonoBehaviour
{
    static private Dictionary<string, System.Action> _callbacks = new Dictionary<string, System.Action>();

    static public void AddCallback(string param, System.Action callback)
    {
        if (_callbacks.ContainsKey(param))
        {
            _callbacks[param] = callback;
        }
        else
        {
            _callbacks.Add(param, callback);
        }
    }

    static public void RemoveCallback(string param)
    {
        _callbacks.Remove(param);
    }

    public void OnAnimationEvent(string strParam)
    {
        if (_callbacks.ContainsKey(strParam))
        {
            _callbacks[strParam].Invoke();
        }
    }
}