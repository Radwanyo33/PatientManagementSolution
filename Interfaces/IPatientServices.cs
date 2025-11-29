using PatientManagementSolution.Models;
using PatientManagementSolution.Services;
namespace PatientManagementSolution.Interfaces
{
    public interface IPatientServices
    {
        Task<List<PatientModel>> GetAllPatient();
        Task<PatientModel?> GetPatientById(string id);
        Task<PatientModel> AddPatient(PatientModel patient);
        Task<PatientModel?> UpdatePatient(int id, PatientModel patient);
        Task<bool> DeletePatient(int id);
        Task<PatientModel?> GetPatientByIntId(int id);
    }
}
