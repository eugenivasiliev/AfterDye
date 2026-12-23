using System;
using UnityEngine;
using UnityEngine.Events;

namespace Tween
{
    [Serializable]
    public abstract class Tween<Type>
    {
        public abstract Type Value { get; }
        [SerializeField] protected Type startValue;
        public Type StartValue { get => startValue; set => startValue = value; }
        [SerializeField] protected Type endValue;
        public Type EndValue { get => endValue; set => endValue = value; }
        [SerializeField, Range(0 , 1)] protected float t;
        public float T { get => t; set => t = value; }
        [SerializeField] protected float duration;
        public float Duration { get => duration; set => duration = value; }
        public bool IsDone => t >= 1;
        [SerializeField] protected bool clamped;
        public bool Clamped { get => clamped; set => clamped = value; }
        [SerializeField] protected bool reversing;
        public bool Reversing { get => reversing; set => reversing = value; }

        [SerializeField] protected UnityEvent onStart;
        public UnityEvent OnStart { get { 
            if(onStart == null) onStart = new UnityEvent();
            return onStart;
            }
            set => onStart = value; 
        }
        [SerializeField] protected UnityEvent onUpdate;
        public UnityEvent OnUpdate { get { 
            if(onUpdate == null) onUpdate = new UnityEvent();
            return onUpdate;
            }
            set => onUpdate = value; 
        }
        [SerializeField] protected UnityEvent onComplete;
        public UnityEvent OnComplete { get { 
            if(onComplete == null) onComplete = new UnityEvent();
            return onComplete;
            }
            set => onComplete = value; 
        }

        public void Init(Type startValue, Type endValue, float t = 0, float duration = 1, bool clamped = false, bool reversing = false,
        UnityEvent onStart = null, UnityEvent onUpdate = null, UnityEvent onComplete = null)
        {
            this.startValue = startValue;
            this.endValue = endValue;
            this.t = t;
            this.duration = duration;
            this.clamped = clamped;
            this.reversing = reversing;
            this.onStart = onStart;
            this.onUpdate = onUpdate;
            this.onComplete = onComplete;
            onStart?.Invoke();
        }

        public void Update(float dt)
        {
            t += ( reversing ? -1 : 1 ) * dt / duration;
            if(clamped) t = Mathf.Clamp01(t);

            onUpdate?.Invoke();
            if(IsDone) onComplete?.Invoke();
        }

        public void Reverse() => reversing = !reversing;
        public void Reverse(bool state) => reversing = state;
    }

    [Serializable]
    public class Tweenf : Tween<float>
    {
        public override float Value => (1 - t) * startValue + t * endValue;
    }

    [Serializable]
    public class TweenV2 : Tween<Vector2>
    {
        public override Vector2 Value => (1 - t) * startValue + t * endValue;
    }

    [Serializable]
    public class TweenCWValues : Tween<ColourWheelUI.UIValues>
    {
        public override ColourWheelUI.UIValues Value => ColourWheelUI.UIValues.Lerp(startValue, endValue, t);
    }
}
