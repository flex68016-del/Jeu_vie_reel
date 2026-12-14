namespace LomeLife.Player
{
    /// <summary>
    /// Interface pour les objets avec lesquels le joueur peut interagir (comptoir, PNJ, véhicule…).
    /// </summary>
    public interface IInteractable
    {
        string InteractionPrompt { get; }
        void Interact();
    }
}
