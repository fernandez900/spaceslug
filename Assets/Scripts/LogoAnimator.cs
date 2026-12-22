using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceSlug
{
    public class LogoAnimator : MonoBehaviour
    {
        [Header("Entrance Slam")]
        public float entranceDuration = 0.55f;
        public float startScale = 2.2f;

        [Header("Idle Float & Pulse")]
        public float floatAmplitude = 8f;
        public float floatSpeed = 2.0f;
        public float pulseAmount = 0.035f;
        public float pulseSpeed = 2.5f;

        private Vector3 basePosition;
        private Vector3 baseScale;
        private Graphic targetGraphic;
        private bool entranceDone;

        private void Awake()
        {
            basePosition = transform.localPosition;
            baseScale = transform.localScale;
            targetGraphic = GetComponent<Graphic>();
        }

        private void OnEnable()
        {
            entranceDone = false;
            StartCoroutine(PlayEntrance());
        }

        private IEnumerator PlayEntrance()
        {
            float t = 0f;
            Color c = targetGraphic != null ? targetGraphic.color : Color.white;
            if (targetGraphic != null)
            {
                c.a = 0f;
                targetGraphic.color = c;
            }

            while (t < entranceDuration)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / entranceDuration);
                float ease = 1f - Mathf.Pow(1f - p, 3f);

                transform.localScale = Vector3.Lerp(baseScale * startScale, baseScale, ease);
                if (targetGraphic != null)
                {
                    c.a = ease;
                    targetGraphic.color = c;
                }
                yield return null;
            }

            transform.localScale = baseScale;
            entranceDone = true;
        }

        private void Update()
        {
            if (!entranceDone) return;

            float yOffset = Mathf.Sin(Time.unscaledTime * floatSpeed) * floatAmplitude;
            transform.localPosition = basePosition + new Vector3(0f, yOffset, 0f);

            float scaleOffset = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount;
            transform.localScale = baseScale * scaleOffset;
        }
    }
}
