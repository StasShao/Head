namespace ProjectFiles.Scripts.Services
{
    public interface IInputControllable
    {
        bool IsWeaponAim { get; }
        bool Grab { get; }
        bool Drop { get; }
        float  Horizontal { get;}
        float Vertical { get;}
        float MouseX { get;}
        float MouseY { get;}
        void SetDirection(float vertical, float horizontal);
        void SetMouseDirection(float mouseX, float mouseY);
        void GrabInput(bool grab);
        void DropInput(bool drop);
        void WeaponAim(bool aim);
    }
}