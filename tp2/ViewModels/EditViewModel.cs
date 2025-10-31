namespace tp2.ViewModels
{
    public class EditViewModel : CreateViewModel
    {
        public int ProductId { get; set; }
        public string ExistingImagePath { get; set; } // pour afficher l'image actuelle
    }
}
