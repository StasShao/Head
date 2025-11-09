using ProjectFiles.Scripts.Services;

namespace ProjectFiles.Scripts.Mono
{
    public class InputController:IInputControllable
    {
        public bool IsWeaponAim { get;private set; }
        public bool Grab { get;private set; }
        public bool Drop { get;private set; }
        public float Horizontal { get; private set; }
        public float Vertical { get; private set; }
        public float MouseX { get; private set; }
        public float MouseY { get; private set; }
        public void SetDirection(float vertical, float horizontal)
        {
            Vertical = vertical;
            Horizontal = horizontal;
        }
        public void SetMouseDirection(float mouseX, float mouseY)
        {
            MouseX = mouseX;
            MouseY = mouseY;
        }
        public void GrabInput(bool grab)
        {
           Grab = grab;
        }
        public void DropInput(bool drop)
        {
            Drop = drop;
        }

        public void WeaponAim(bool aim)
        {
            IsWeaponAim = aim;
        }
    }
}