using UnityEngine;

namespace AlmightyOrbit
{
    /// <summary>
    /// Minimal clip switcher for the Orbit sample character.
    /// Plays "Idle" on start and crossfades between "Idle" (key 1) and "Wave" (key 2).
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class OrbitClipPlayer : MonoBehaviour
    {
        [Tooltip("Animator with Idle and Wave states wired to the Orbit clips.")]
        public Animator animator;

        [Tooltip("Crossfade duration in seconds when switching clips.")]
        public float crossfadeSeconds = 0.2f;

        private void Start()
        {
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }
            if (animator != null)
            {
                animator.Play("Idle");
            }
        }

        private void Update()
        {
            if (animator == null) return;

            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                animator.CrossFade("Idle", crossfadeSeconds);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                animator.CrossFade("Wave", crossfadeSeconds);
            }
        }
    }
}
