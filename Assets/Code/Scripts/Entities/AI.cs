using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public abstract class AI<TEnum> : Entity where TEnum : Enum
{
    private TEnum _state;
    private float _stateChangedAt = 0f;
    private Dictionary<TEnum, Action> _handlers;

    protected override void Awake()
    {
        base.Awake();
        CacheStateHandlers();
        Debug.Log(_handlers);
    }
    
    protected virtual void FixedUpdate()
    {
        if (_handlers.TryGetValue(_state, out var action))
            action.Invoke();
    }
    
    /// <summary>
    /// Build the dictionary { EnumValue -> Method } by scanning attributes.
    /// </summary>
    private void CacheStateHandlers()
    {
        _handlers = new Dictionary<TEnum, Action>();

        var methods = GetType().GetMethods(
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        foreach (var method in methods)
        {
            var attr = method.GetCustomAttribute<StateHandlerAttribute>();
            if (attr == null) continue;

            // Convert int back to the actual enum type
            var enumValue = (TEnum)Enum.ToObject(typeof(TEnum), attr.State);

            // Link method to delegate
            var action = (Action)Delegate.CreateDelegate(typeof(Action), this, method);
            _handlers[enumValue] = action;
        }
    }
    
    public TEnum GetState()
    {
        return _state;
    }

    public bool IsState(TEnum state)
    {
        return _state.Equals(state);
    }
    
    public void SetState(TEnum newState)
    {
        if (IsState(newState)) return;
        
        _state = newState;
        _stateChangedAt = Time.time;
    }
    
    protected float GetStateTime()
    {
        return Time.time - _stateChangedAt;
    }
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class StateHandlerAttribute : Attribute
{
    public int State { get; }
    public StateHandlerAttribute(int state)
    {
        State = state;
    }
}