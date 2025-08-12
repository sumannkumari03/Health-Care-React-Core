using Health_Care_React_Core.Models;
using Health_Care_React_Core.Repository;

namespace Health_Care_React_Core.Service
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _repository;

        public AppointmentService(IAppointmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Appointment>> GetAllAppointmentsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Appointment> GetAppointmentByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAppointmentAsync(Appointment appointment)
        {
            await _repository.AddAsync(appointment);
        }

        public async Task UpdateAppointmentAsync(Appointment appointment)
        {
            if (await _repository.ExistsAsync(appointment.Id))
            {
                await _repository.UpdateAsync(appointment);
            }
        }

        public async Task DeleteAppointmentAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }

}
