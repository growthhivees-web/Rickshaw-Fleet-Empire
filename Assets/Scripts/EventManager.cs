using System;
using UnityEngine;

namespace RickshawFleetEmpire
{
    /// <summary>Timed fleet events: Rain raises demand 2.5x, Eid gives a 3x fleet bonus. Start/stop by method or auto-scheduler; multipliers are read-only properties.</summary>
    public class EventManager : MonoBehaviour
    {
        public enum GameEvent { None, Rain, Eid }

        [Header("Durations (seconds)")]
        public float rainDuration = 30f;
        public float eidDuration = 45f;
        public float cooldownBetweenEvents = 60f;
        public float randomEventDelay = 90f;

        [Header("Multipliers")]
        public float rainDemandMultiplier = 2.5f;
        public float eidFleetMultiplier = 3f;

        [Header("Scheduler")]
        public bool autoScheduleEvents = true;

        public GameEvent CurrentEvent { get; private set; } = GameEvent.None;
        public float EventTimeRemaining { get; private set; }
        public float DemandMultiplier => CurrentEvent == GameEvent.Rain ? rainDemandMultiplier : 1f;
        public float FleetBonusMultiplier => CurrentEvent == GameEvent.Eid ? eidFleetMultiplier : 1f;
        public bool IsEventActive => CurrentEvent != GameEvent.None;

        public event Action<GameEvent> OnEventStarted;
        public event Action<GameEvent> OnEventEnded;

        private float cooldownTimer;
        private float scheduleTimer;

        private void Start() { scheduleTimer = randomEventDelay; }

        private void Update()
        {
            if (IsEventActive)
            {
                EventTimeRemaining -= Time.deltaTime;
                if (EventTimeRemaining <= 0f) StopEvent();
                return;
            }
            cooldownTimer = Mathf.Max(0f, cooldownTimer - Time.deltaTime);
            if (!autoScheduleEvents || cooldownTimer > 0f) return;
            scheduleTimer -= Time.deltaTime;
            if (scheduleTimer <= 0f) StartRandomEvent();
        }

        public bool StartRain() { return TryStartEvent(GameEvent.Rain, rainDuration); }
        public bool StartEid() { return TryStartEvent(GameEvent.Eid, eidDuration); }

        public bool TryStartEvent(GameEvent gameEvent, float duration)
        {
            if (gameEvent == GameEvent.None || IsEventActive || duration <= 0f) return false;
            CurrentEvent = gameEvent;
            EventTimeRemaining = duration;
            OnEventStarted?.Invoke(gameEvent);
            return true;
        }

        public void StopEvent()
        {
            if (!IsEventActive) return;
            GameEvent ended = CurrentEvent;
            CurrentEvent = GameEvent.None;
            EventTimeRemaining = 0f;
            cooldownTimer = cooldownBetweenEvents;
            scheduleTimer = randomEventDelay;
            OnEventEnded?.Invoke(ended);
        }

        private void StartRandomEvent()
        {
            GameEvent next = UnityEngine.Random.value < 0.5f ? GameEvent.Rain : GameEvent.Eid;
            float duration = next == GameEvent.Rain ? rainDuration : eidDuration;
            TryStartEvent(next, duration);
        }
    }
}
