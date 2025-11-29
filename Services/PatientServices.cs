using Microsoft.EntityFrameworkCore;
using PatientManagementSolution.Data;
using PatientManagementSolution.Interfaces;
using PatientManagementSolution.Models;
namespace PatientManagementSolution.Services
{
    public class PatientServices : IPatientServices
    {
        private readonly ApplicationDbContext _context;

        public PatientServices(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PatientModel>> GetAllPatient()
        {
            var result = await _context.Patients.ToListAsync();
            return result;   
        }

        public async Task<PatientModel?> GetPatientById(string id)
        {
            var result = await _context.Patients.FirstOrDefaultAsync(p => p.patientId == id);
            return result;
        }

        public async Task<PatientModel> AddPatient(PatientModel patient)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            return patient;
        }

        public async Task<PatientModel?> UpdatePatient(int id, PatientModel patient)
        {
            var existingPatient = await _context.Patients.FindAsync(id);

            if (existingPatient == null)
                return null;
            existingPatient.patientId = patient.patientId;
            existingPatient.patientName = patient.patientName;
            existingPatient.patientAge = patient.patientAge;
            existingPatient.patientGender = patient.patientGender;
            existingPatient.patientMobileNumber = patient.patientMobileNumber;
            existingPatient.updatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingPatient;
        }

        public async Task<bool> DeletePatient(int id)
        {
            var result = await _context.Patients.FindAsync(id);
            if (result == null)
                return false;
            _context.Patients.Remove(result);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PatientModel?> GetPatientByIntId(int id)
        {
            return await _context.Patients.FindAsync(id);
        }
    }
}
