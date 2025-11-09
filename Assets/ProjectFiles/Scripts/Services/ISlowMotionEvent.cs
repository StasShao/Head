using System.Linq.Expressions;

namespace ProjectFiles.Scripts.Services
{
    public interface ISlowMotionEvent
    {
        EventGameState GameState { get; }
        void EventMotion();
        void ChangeGameState(EventGameState newGameState); 
        enum EventGameState
        {
            SLOWMOTION,
            RESUME
        }
    }
}