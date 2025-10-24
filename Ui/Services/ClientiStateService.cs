namespace Ui.Services
{
    public class ClientiStateService
    {
        // Evento a cui i componenti possono iscriversi
        public event Action OnChange;

        // Metodo per notificare tutti i sottoscrittori
        public void NotifyClientiChanged()
        {
            OnChange?.Invoke();
        }
    }
}
