using UnityEngine;
using UnityEngine.UI;

namespace GlowOrbit.UI
{
    /// <summary>
    /// Lightweight UI component that adds subtle cyber neon pulsing glow and breathing scale
    /// to primary interactive buttons or highlights.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class UIGlowEffect : MonoBehaviour
    {
        [Header("Pulse Settings")]
        public bool pulseScale = true;
        public float scaleMin = 0.98f;
        public float scaleMax = 1.03f;
        public float pulseSpeed = 2.5f;

        [Header("Glow Alpha Settings")]
        public bool pulseGlowAlpha = true;
        public Graphic targetGraphic;
        public float alphaMin = 0.65f;
        public float alphaMax = 1.0f;

        private RectTransform _rectTransform;
        private Vector3 _initialScale;
        private Color _initialColor;
        private float _timer = 0f;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _initialScale = _rectTransform.localScale;

            if (targetGraphic == null)
            {
                targetGraphic = GetComponent<Graphic>();
            }

            if (targetGraphic != null)
            {
                _initialColor = targetGraphic.color;
            }
        }

        private void OnEnable()
        {
            _timer = Random.Range(0f, Mathf.PI * 2f); // Offset phase so not all buttons pulse identically
        }

        private void OnDisable()
        {
            if (_rectTransform != null)
            {
                _rectTransform.localScale = _initialScale;
            }
            if (targetGraphic != null)
            {
                targetGraphic.color = _initialColor;
            }
        }

        private void Update()
        {
            _timer += Time.unscaledDeltaTime * pulseSpeed;
            float sinVal = (Mathf.Sin(_timer) + 1f) * 0.5f; // Normalized 0..1

            if (pulseScale && _rectTransform != null)
            {
                float s = Mathf.Lerp(scaleMin, scaleMax, sinVal);
                _rectTransform.localScale = new Vector3(_initialScale.x * s, _initialScale.y * s, _initialScale.z);
            }

            if (pulseGlowAlpha && targetGraphic != null)
            {
                float a = Mathf.Lerp(alphaMin, alphaMax, sinVal);
                Color c = _initialColor;
                c.a = _initialColor.a * a;
                targetGraphic.color = c;
            }
        }
    }
}
