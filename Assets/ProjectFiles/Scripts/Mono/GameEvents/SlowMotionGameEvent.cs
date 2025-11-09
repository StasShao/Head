using ProjectFiles.Scripts.Services;
using UnityEngine;

namespace ProjectFiles.Scripts.Mono.GameEvents
{
    public class SlowMotionGameEvent:ISlowMotionEvent
    {
        public ISlowMotionEvent.EventGameState GameState { get;private set; }

        public void EventMotion()
        {
            switch (GameState)
            {
                case ISlowMotionEvent.EventGameState.SLOWMOTION:
                    Time.timeScale =0.25f;
                    break;
                case ISlowMotionEvent.EventGameState.RESUME:
                    Time.timeScale = 1.0f;
                    break;
            }
        }
        public void ChangeGameState(ISlowMotionEvent.EventGameState newGameState)
        {
            GameState = newGameState;
        }
    }
}