namespace HealthcareSystem.Models
{
    /// <summary>
    /// Represents a prescription in the healthcare system
    /// </summary>
    public class Prescription
    {
        public int Id { get; }
        public int PatientId { get; }
        public string MedicationName { get; }
        public DateTime DateIssued { get; }

        /// <summary>
        /// Initializes a new instance of the Prescription class
        /// </summary>
        /// <param name="id">Unique prescription identifier</param>
        /// <param name="patientId">ID of the patient this prescription belongs to</param>
        /// <param name="medicationName">Name of the prescribed medication</param>
        /// <param name="dateIssued">Date when the prescription was issued</param>
        public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)
        {
            Id = id;
            PatientId = patientId;
            MedicationName = medicationName;
            DateIssued = dateIssued;
        }

        public override string ToString()
        {
            return $"Prescription [ID: {Id}, PatientID: {PatientId}, Medication: {MedicationName}, Date: {DateIssued:yyyy-MM-dd}]";
        }
    }
}