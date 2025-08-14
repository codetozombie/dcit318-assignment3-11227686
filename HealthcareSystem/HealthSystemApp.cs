using HealthcareSystem.Models;
using HealthcareSystem.Repository;

namespace HealthcareSystem
{
    /// <summary>
    /// Main healthcare system application class
    /// </summary>
    public class HealthSystemApp
    {
        private readonly Repository<Patient> _patientRepo;
        private readonly Repository<Prescription> _prescriptionRepo;
        private readonly Dictionary<int, List<Prescription>> _prescriptionMap;

        public HealthSystemApp()
        {
            _patientRepo = new Repository<Patient>();
            _prescriptionRepo = new Repository<Prescription>();
            _prescriptionMap = new Dictionary<int, List<Prescription>>();
        }

        /// <summary>
        /// Seeds the repositories with sample data
        /// </summary>
        public void SeedData()
        {
            Console.WriteLine("Seeding healthcare data...\n");

            // Add sample patients
            _patientRepo.Add(new Patient(1, "John Smith", 35, "Male"));
            _patientRepo.Add(new Patient(2, "Mary Johnson", 28, "Female"));
            _patientRepo.Add(new Patient(3, "Robert Brown", 42, "Male"));

            Console.WriteLine("Added 3 patients to the system.");

            // Add sample prescriptions
            _prescriptionRepo.Add(new Prescription(101, 1, "Aspirin 100mg", DateTime.Now.AddDays(-10)));
            _prescriptionRepo.Add(new Prescription(102, 1, "Lisinopril 10mg", DateTime.Now.AddDays(-5)));
            _prescriptionRepo.Add(new Prescription(103, 2, "Metformin 500mg", DateTime.Now.AddDays(-7)));
            _prescriptionRepo.Add(new Prescription(104, 2, "Atorvastatin 20mg", DateTime.Now.AddDays(-3)));
            _prescriptionRepo.Add(new Prescription(105, 3, "Omeprazole 40mg", DateTime.Now.AddDays(-1)));

            Console.WriteLine("Added 5 prescriptions to the system.\n");
        }

        /// <summary>
        /// Builds the prescription map by grouping prescriptions by patient ID
        /// </summary>
        public void BuildPrescriptionMap()
        {
            Console.WriteLine("Building prescription map...");

            var allPrescriptions = _prescriptionRepo.GetAll();

            foreach (var prescription in allPrescriptions)
            {
                if (!_prescriptionMap.ContainsKey(prescription.PatientId))
                {
                    _prescriptionMap[prescription.PatientId] = new List<Prescription>();
                }
                _prescriptionMap[prescription.PatientId].Add(prescription);
            }

            Console.WriteLine($"Prescription map built with {_prescriptionMap.Count} patient entries.\n");
        }

        /// <summary>
        /// Prints all patients in the system
        /// </summary>
        public void PrintAllPatients()
        {
            Console.WriteLine("=== All Patients ===");
            var patients = _patientRepo.GetAll();

            if (patients.Count == 0)
            {
                Console.WriteLine("No patients found.");
                return;
            }

            foreach (var patient in patients)
            {
                Console.WriteLine(patient);
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Retrieves prescriptions for a specific patient from the dictionary
        /// </summary>
        /// <param name="patientId">The patient ID to look up</param>
        /// <returns>List of prescriptions for the patient</returns>
        public List<Prescription> GetPrescriptionsByPatientId(int patientId)
        {
            if (_prescriptionMap.TryGetValue(patientId, out var prescriptions))
            {
                return prescriptions;
            }
            return new List<Prescription>();
        }

        /// <summary>
        /// Prints all prescriptions for a specific patient
        /// </summary>
        /// <param name="patientId">The patient ID to display prescriptions for</param>
        public void PrintPrescriptionsForPatient(int patientId)
        {
            var patient = _patientRepo.GetById(p => p.Id == patientId);
            
            if (patient == null)
            {
                Console.WriteLine($"Patient with ID {patientId} not found.");
                return;
            }

            Console.WriteLine($"=== Prescriptions for {patient.Name} (ID: {patientId}) ===");
            
            var prescriptions = GetPrescriptionsByPatientId(patientId);

            if (prescriptions.Count == 0)
            {
                Console.WriteLine("No prescriptions found for this patient.");
                return;
            }

            foreach (var prescription in prescriptions)
            {
                Console.WriteLine($"  - {prescription}");
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Displays a summary of the healthcare system
        /// </summary>
        public void DisplaySystemSummary()
        {
            Console.WriteLine("=== Healthcare System Summary ===");
            Console.WriteLine($"Total Patients: {_patientRepo.GetAll().Count}");
            Console.WriteLine($"Total Prescriptions: {_prescriptionRepo.GetAll().Count}");
            Console.WriteLine($"Patients with Prescriptions: {_prescriptionMap.Count}");
            
            var totalPrescriptionsByPatient = _prescriptionMap.Values.Sum(list => list.Count);
            Console.WriteLine($"Total Prescriptions (via map): {totalPrescriptionsByPatient}");
            Console.WriteLine();
        }
    }
}