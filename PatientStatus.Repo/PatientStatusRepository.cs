using Microsoft.EntityFrameworkCore;
using PatientStatus.Repo.Models;

namespace PatientStatus.Repo
{
    public class PatientStatusRepository : IPatientStatusRepository
    {
        private readonly PatientDbContext _context;

        public PatientStatusRepository(PatientDbContext context) => _context = context;

        public async  Task<List<Patient>> GetPatientsAsync() 
        {
            return await _context.Patients
                .AsNoTracking()
                .OrderBy(o=> o.StatusId)
                .ThenBy(o=> o.LastName)                
                .ToListAsync();
        }

        public async Task UpdatePatientAsync(Patient updated)
        {
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.Id == updated.Id);

            if (patient == null) return;

            patient.StatusId = updated.StatusId;
            patient.LastName = updated.LastName;
            patient.FirstName = updated.FirstName;

            await _context.SaveChangesAsync();
        }
    }
}
