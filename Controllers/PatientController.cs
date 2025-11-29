using Microsoft.AspNetCore.Mvc;
using PatientManagementSolution.Interfaces;
using PatientManagementSolution.Models;

namespace PatientManagementSolution.Controllers
{
    public class PatientController : Controller
    {
        private readonly IPatientServices _services;

        public PatientController(IPatientServices service)
        {
            _services = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<PatientModel>>> Index()
        {
            try
            {
                var patients = await _services.GetAllPatient();
                return View(patients);
            }
            catch (Exception ex) {
                return StatusCode(500, ex.Message);         
            }
            
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PatientModel>> Details(string id)
        {
            var patient = await _services.GetPatientById(id);
                
            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PatientModel patient)
        {
            try 
            {
                if(ModelState.IsValid)
                {
                    patient.createdAt = DateTime.UtcNow;
                    patient.updatedAt = DateTime.UtcNow;

                    var result = await _services.AddPatient(patient);

                    TempData["SuccessMessage"] = "Patient Added Successfully!";

                    return RedirectToAction(nameof(Index));
                }
                return View(patient);
            }catch(Exception ex)
            {
                ModelState.AddModelError("","An error occurred while adding the new patient. Please try again!");
                return View(patient);
            }
        }

        
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _services.GetPatientByIntId(id);

            if(patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PatientModel patient)
        {
            try
            {
                if (id != patient.Id)
                {
                    return NotFound();
                }
                if (ModelState.IsValid)
                {
                    var upadtedPatient = await _services.UpdatePatient(id, patient);
                    if (upadtedPatient == null)
                    {
                        return NotFound();
                    }
                    TempData["SuccessMessage"] = "Patient has been updated successfully!";
                    return RedirectToAction(nameof(Index));
                }

                return View(patient);
            }
            catch (Exception ex) {
                ModelState.AddModelError("","An error occurred while updating the patient!");

                return View(patient);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _services.GetPatientByIntId(id);
            if(patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        // POST: Patient/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var result = await _services.DeletePatient(id);

                if (!result) return NotFound();
                TempData["SuccessMessage"] = "Patient Deleted Successfully!";

                return RedirectToAction(nameof(Index));
            }catch(Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while attempting to Delete patient!";
                return RedirectToAction(nameof(Index), new { id });
            }
        }
    }
}
