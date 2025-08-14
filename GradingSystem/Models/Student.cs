namespace GradingSystem.Models
{
    /// <summary>
    /// Represents a student with their academic information
    /// </summary>
    public class Student
    {
        public int Id { get; }
        public string FullName { get; }
        public int Score { get; }

        /// <summary>
        /// Initializes a new instance of the Student class
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <param name="fullName">Student's full name</param>
        /// <param name="score">Student's score</param>
        public Student(int id, string fullName, int score)
        {
            Id = id;
            FullName = fullName;
            Score = score;
        }

        /// <summary>
        /// Calculates and returns the grade based on the score
        /// </summary>
        /// <returns>Letter grade (A, B, C, D, or F)</returns>
        public string GetGrade()
        {
            return Score switch
            {
                >= 80 and <= 100 => "A",
                >= 70 and <= 79 => "B",
                >= 60 and <= 69 => "C",
                >= 50 and <= 59 => "D",
                < 50 => "F",
                _ => "Invalid"
            };
        }

        public override string ToString()
        {
            return $"Student [ID: {Id}, Name: {FullName}, Score: {Score}, Grade: {GetGrade()}]";
        }
    }
}