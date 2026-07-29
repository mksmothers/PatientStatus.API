using PatientStatus.Repo.Models;

namespace PatientStatus.Repo
{
    public  interface IPatientStatusRepository   
    {
        Task<List<Patient>> GetPatientsAsync();
        Task UpdatePatientAsync(Patient updated);
    }
}
