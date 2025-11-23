using EventTrackerApp.Models;
using Microsoft.AspNetCore.Components; // Necesario para NavigationManager

namespace EventTrackerApp.Services
{
    // 6. Implementación de Gestión de Estado para Sesión de Usuario
    public class SessionState
    {
        public string? CurrentUserId { get; private set; }
        public bool IsAuthenticated => !string.IsNullOrEmpty(CurrentUserId);
        public List<Event> Events { get; private set; } = new List<Event>();

        private readonly NavigationManager _navigationManager;

        public SessionState(NavigationManager navigationManager)
        {
            _navigationManager = navigationManager;
            // Simulación de inicio de sesión de usuario (puede ser anónimo)
            CurrentUserId = Guid.NewGuid().ToString();
            
            // Inicializar datos de ejemplo
            InitializeEvents();
        }

        private void InitializeEvents()
        {
            Events = new List<Event>
            {
                new Event { Id = 1, Title = "Conferencia Anual de Desarrollo Web", Date = DateTime.Now.AddDays(7), Location = "Auditorio Central", MaxCapacity = 200, CurrentAttendees = 150 },
                new Event { Id = 2, Title = "Taller de IA y Blazor", Date = DateTime.Now.AddDays(14), Location = "Sala Beta", MaxCapacity = 50, CurrentAttendees = 45 },
                new Event { Id = 3, Title = "Meetup de C# y .NET", Date = DateTime.Now.AddDays(30), Location = "Oficina Remota", MaxCapacity = 100, CurrentAttendees = 80 }
            };
        }

        public void RegisterUser(string userName)
        {
            // En un app real, esto manejaría el registro y la asignación de un ID de sesión/usuario.
            Console.WriteLine($"Usuario registrado: {userName}");
        }

        public void ToggleAttendance(Event eventToUpdate)
        {
            var existingEvent = Events.FirstOrDefault(e => e.Id == eventToUpdate.Id);
            if (existingEvent != null)
            {
                if (existingEvent.IsUserAttending)
                {
                    existingEvent.IsUserAttending = false;
                    existingEvent.CurrentAttendees--;
                }
                else if (existingEvent.CurrentAttendees < existingEvent.MaxCapacity)
                {
                    existingEvent.IsUserAttending = true;
                    existingEvent.CurrentAttendees++;
                }
                // Disparar evento para notificar cambios si fuera necesario, o simplemente re-renderizar.
            }
        }
    }
}