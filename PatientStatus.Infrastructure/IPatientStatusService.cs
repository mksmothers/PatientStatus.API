using PatientStatus.Repo.Models;

namespace PatientStatus.Infrastructure
{
    public interface IPatientStatusService
    {
        Task<List<Patient>> GetPatientsAsync();
        Task UpdatePatientAsync(Patient updated);
        }
}
