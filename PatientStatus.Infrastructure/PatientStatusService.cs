using PatientStatus.Repo;
using PatientStatus.Repo.Models;


namespace PatientStatus.Infrastructure
{
    public class PatientStatusService : IPatientStatusService
    {
        private readonly IPatientStatusRepository _repo;

        public PatientStatusService(IPatientStatusRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Patient>> GetPatientsAsync()
        {
            return _repo.GetPatientsAsync();
        }
        
        public Task UpdatePatientAsync(Patient updated)
        {
            return _repo.UpdatePatientAsync(updated);
        }

    }
}
