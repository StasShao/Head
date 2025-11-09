namespace ProjectFiles.Scripts.Services
{
    public interface IGrabber
    {
        ICharacter Owner { get; }
        IWeapon EquippedWeapon { get; }
        void SetOwner(ICharacter owner);
        void EquipWeapon(IWeapon weapon);
        void DropWeapon();
    }
}