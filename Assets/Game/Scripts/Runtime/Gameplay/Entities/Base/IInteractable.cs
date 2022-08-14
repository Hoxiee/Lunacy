namespace Lunacy.Runtime.Gameplay.Entities.Base
{
    public interface IInteractable
    {
        public string VisibleName { get; set; }
        
        public void Interact();
    }
}