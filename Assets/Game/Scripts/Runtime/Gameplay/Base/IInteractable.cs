namespace Game.Scripts.Runtime.Gameplay.Base
{
    public interface IInteractable
    {
        public string VisibleName { get; set; }
        
        public void Interact();
    }
}