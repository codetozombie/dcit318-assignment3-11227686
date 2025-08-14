namespace HealthcareSystem.Models
{
    /// <summary>
    /// Represents a patient in the healthcare system
    /// </summary>
    public class Patient
    {
        public int Id { get; }
        public string Name { get; }
        public int Age { get; }
        public string Gender { get; }

        /// <summary>
        /// Initializes a new instance of the Patient class
        /// </summary>
        /// <param name="id">Unique patient identifier</param>
        /// <param name="name">Patient's full name</param>
        /// <param name="age">Patient's age</param>
        /// <param name="gender">Patient's gender</param>
        public Patient(int id, string name, int age, string gender)
        {
            Id = id;
            Name = name;
            Age = age;
            Gender = gender;
        }

        public override string ToString()
        {
            return $"Patient [ID: {Id}, Name: {Name}, Age: {Age}, Gender: {Gender}]";
        }
    }
}