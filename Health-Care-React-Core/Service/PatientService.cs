using Health_Care_React_Core.Models;
using Health_Care_React_Core.Repository;

namespace Health_Care_React_Core.Service
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _repository;

        public PatientService(IPatientRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Patient>> GetAllPatientsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Patient> GetPatientByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddPatientAsync(Patient patient)
        {
            await _repository.AddAsync(patient);
        }

        public async Task UpdatePatientAsync(Patient patient)
        {
            if (await _repository.ExistsAsync(patient.Id))
            {
                await _repository.UpdateAsync(patient);
            }
        }

        public async Task DeletePatientAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }

}
