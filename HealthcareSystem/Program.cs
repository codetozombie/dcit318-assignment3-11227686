using HealthcareSystem;

namespace HealthcareSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Healthcare Management System ===\n");

            // Instantiate HealthSystemApp
            var healthSystem = new HealthSystemApp();

            // Call SeedData()
            healthSystem.SeedData();

            // Call BuildPrescriptionMap()
            healthSystem.BuildPrescriptionMap();

            // Print all patients
            healthSystem.PrintAllPatients();

            // Display system summary
            healthSystem.DisplaySystemSummary();

            // Select PatientId and display all prescriptions for that patient
            Console.WriteLine("Displaying prescriptions for individual patients:\n");
            
            // Show prescriptions for patient ID 1
            healthSystem.PrintPrescriptionsForPatient(1);

            // Show prescriptions for patient ID 2
            healthSystem.PrintPrescriptionsForPatient(2);

            // Show prescriptions for patient ID 3
            healthSystem.PrintPrescriptionsForPatient(3);

            // Test with non-existent patient
            healthSystem.PrintPrescriptionsForPatient(999);

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}