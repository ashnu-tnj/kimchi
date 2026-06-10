using System.Collections;
using UnityEngine;

namespace NumberLegends.Abilities
{
    /// <summary>
    /// Number 67: briefly slows the world while the hero keeps acting at near
    /// full speed. Triggers when surrounded, giving young players breathing room.
    /// </summary>
    public class TimeSlowAbility : Ability
    {
        [SerializeField, Range(0.1f, 0.9f)] private float slowTimeScale = 0.3f;
        [SerializeField] private float slowDuration = 2.5f;
        [SerializeField] private float surroundedRadius = 3f;
        [SerializeField] private int surroundedCount = 5;

        private bool active;

        protected override bool ShouldActivate() =>
            !active && CountEnemiesWithin(surroundedRadius) >= surroundedCount;

        protected override void Activate() => StartCoroutine(RunSlow());

        private IEnumerator RunSlow()
        {
            active = true;
            Time.timeScale = slowTimeScale;

            // Compensate the hero so only the world slows down.
            Player.Stats.SpeedMultiplier /= slowTimeScale;
            Player.Stats.AttackSpeedMultiplier /= slowTimeScale;

            yield return new WaitForSecondsRealtime(slowDuration);

            Player.Stats.SpeedMultiplier *= slowTimeScale;
            Player.Stats.AttackSpeedMultiplier *= slowTimeScale;

            // Only restore if no other system (pause, transformation) took over.
            if (Mathf.Approximately(Time.timeScale, slowTimeScale))
                Time.timeScale = 1f;

            active = false;
        }
    }
}
