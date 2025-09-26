using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Christina.UI
{
    public class ToggleSwitch : MonoBehaviour, IPointerClickHandler
    {
        [Header("Slider setup")]
        [SerializeField, Range(0, 1f)]
        protected float sliderValue;
        public bool CurrentValue { get; private set; }

        [Header("Sound Manager Control")]
        [Tooltip("If true, this toggle will control the SoundManager's music.")]
        [SerializeField] private bool controlsMusic;
        [Tooltip("If true, this toggle will control the SoundManager's sound effects.")]
        [SerializeField] private bool controlsSound;

        private bool _previousValue;
        private Slider _slider;

        [Header("Animation")]
        [SerializeField, Range(0, 1f)] private float animationDuration = 0.5f;
        [SerializeField]
        private AnimationCurve slideEase =
            AnimationCurve.EaseInOut(0, 0, 1, 1);

        private Coroutine _animateSliderCoroutine;

        [Header("Events")]
        [SerializeField] private UnityEvent onToggleOn;
        [SerializeField] private UnityEvent onToggleOff;

        private ToggleSwitchGroupManager _toggleSwitchGroupManager;
        protected Action transitionEffect;

        protected virtual void OnValidate()
        {
            SetupToggleComponents();
            if (_slider != null) _slider.value = sliderValue;
        }

        private void SetupToggleComponents()
        {
            if (_slider != null) return;
            SetupSliderComponent();
        }

        private void SetupSliderComponent()
        {
            _slider = GetComponent<Slider>();
            if (_slider == null)
            {
                Debug.Log("No slider found!", this);
                return;
            }
            _slider.interactable = false;
            var sliderColors = _slider.colors;
            sliderColors.disabledColor = Color.white;
            _slider.colors = sliderColors;
            _slider.transition = Selectable.Transition.None;
        }

        public void SetupForManager(ToggleSwitchGroupManager manager)
        {
            _toggleSwitchGroupManager = manager;
        }

        protected virtual void Awake()
        {
            SetupSliderComponent();

            // Check if this toggle is specifically meant to control music.
            if (controlsMusic)
            {
                if (SoundManager.Instance != null)
                {
                    onToggleOn.AddListener(SoundManager.Instance.StartMusic);
                    onToggleOff.AddListener(SoundManager.Instance.StopMusic);
                    SetStateWithoutAnimation(SoundManager.Instance.IsMusicPlaying);
                }
                else
                {
                    Debug.LogWarning("Music Toggle Switch could not find a SoundManager instance.", this);
                }
            }

            // Check if this toggle is specifically meant to control sound effects.
            if (controlsSound)
            {
                if (SoundManager.Instance != null)
                {
                    onToggleOn.AddListener(SoundManager.Instance.EnableSound);
                    onToggleOff.AddListener(SoundManager.Instance.DisableSound);
                    SetStateWithoutAnimation(SoundManager.Instance.IsSoundEnabled);
                }
                else
                {
                    Debug.LogWarning("Sound Toggle Switch could not find a SoundManager instance.", this);
                }
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Toggle();
        }

        private void Toggle()
        {
            if (_toggleSwitchGroupManager != null)
                _toggleSwitchGroupManager.ToggleGroup(this);
            else
                SetStateAndStartAnimation(!CurrentValue);
        }

        public void ToggleByGroupManager(bool valueToSetTo)
        {
            SetStateAndStartAnimation(valueToSetTo);
        }

        public void SetStateWithoutAnimation(bool state)
        {
            CurrentValue = state;
            sliderValue = state ? 1 : 0;
            if (_slider != null)
            {
                _slider.value = sliderValue;
            }
        }

        private void SetStateAndStartAnimation(bool state)
        {
            _previousValue = CurrentValue;
            CurrentValue = state;

            if (_previousValue != CurrentValue)
            {
                if (CurrentValue)
                    onToggleOn?.Invoke();
                else
                    onToggleOff?.Invoke();
            }

            if (_animateSliderCoroutine != null)
                StopCoroutine(_animateSliderCoroutine);

            _animateSliderCoroutine = StartCoroutine(AnimateSlider());
        }

        private IEnumerator AnimateSlider()
        {
            float startValue = _slider.value;
            float endValue = CurrentValue ? 1 : 0;

            float time = 0;
            if (animationDuration > 0)
            {
                while (time < animationDuration)
                {
                    time += Time.deltaTime;
                    float lerpFactor = slideEase.Evaluate(time / animationDuration);
                    _slider.value = sliderValue = Mathf.Lerp(startValue, endValue, lerpFactor);
                    transitionEffect?.Invoke();
                    yield return null;
                }
            }
            _slider.value = endValue;
        }
    }
}