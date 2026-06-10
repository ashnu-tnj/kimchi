using System.Collections;
using UnityEngine;

namespace NumberLegends.VFX
{
    /// <summary>
    /// Lightweight screen shake for ultimates and boss spawns (PDR §16).
    /// Attach to the gameplay camera (or the Cinemachine camera's parent).
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        private static CameraShake instance;

        private Vector3 restPosition;
        private Coroutine running;

        private void Awake()
        {
            instance = this;
            restPosition = transform.localPosition;
        }

        public static void Shake(float duration, float magnitude)
        {
            if (instance == null)
                return;

            if (instance.running != null)
                instance.StopCoroutine(instance.running);
            instance.running = instance.StartCoroutine(instance.Run(duration, magnitude));
        }

        private IEnumerator Run(float duration, float magnitude)
        {
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                float falloff = 1f - t / duration;
                transform.localPosition = restPosition + Random.insideUnitSphere * (magnitude * falloff);
                yield return null;
            }

            transform.localPosition = restPosition;
            running = null;
        }
    }
}
