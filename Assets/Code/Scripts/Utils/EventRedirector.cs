using System;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Scripts.Utils
{
    public class EventRedirector : MonoBehaviour
    {
        [SerializeField] private GameObject targetObject;
        [SerializeField] private string targetComponentName;
        [SerializeField] private string methodPrefix;
        [SerializeField] private string methodSuffix;

        private Component _targetComponent;
        private Type _targetType;
        private bool _inactive;
        private readonly Dictionary<string, MethodInfo> _methodCache = new();

        private void Awake()
        {
            if (targetObject == null || string.IsNullOrEmpty(targetComponentName)) return;

            _targetComponent = targetObject.GetComponent(targetComponentName);
            if (_targetComponent != null)
                _targetType = _targetComponent.GetType();

            _inactive = _targetComponent == null || _targetType == null;

            if (_inactive) 
                Debug.LogWarning($"Composant '{targetComponentName}' not found in {targetObject?.name ?? "null"}");
        }

        public void EventHandler(string methodName)
        {
            if (_inactive) return;
            
            methodName = methodPrefix + methodName + methodSuffix;

            if (!_methodCache.TryGetValue(methodName, out var method))
            {
                method = _targetType.GetMethod(methodName, 
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

                _methodCache[methodName] = method;
            }

            if (method == null)
            {
                Debug.LogWarning($"Method '{methodName}' not found in {_targetType.Name}");
                return;
            }

            method.Invoke(_targetComponent, null);
        }
    }
}