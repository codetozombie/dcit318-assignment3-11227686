using GradingSystem.Models;
using GradingSystem.Exceptions;

namespace GradingSystem.Services
{
    /// <summary>
    /// Processes student data from files and generates reports
    /// </summary>
    public class StudentResultProcessor
    {
        /// <summary>
        /// Reads student data from a file and validates the input
        /// </summary>
        /// <param name="inputFilePath">Path to the input file containing student data</param>
        /// <returns>List of validated Student objects</returns>
        /// <exception cref="FileNotFoundException">Thrown if the input file is not found</exception>
        /// <exception cref="GradingSystem.Exceptions.MissingFieldException">Thrown if required fields are missing</exception>
        /// <exception cref="InvalidScoreFormatException">Thrown if score format is invalid</exception>
        public List<Student> ReadStudentsFromFile(string inputFilePath)
        {
            var students = new List<Student>();
            int lineNumber = 0;

            using (var reader = new StreamReader(inputFilePath))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;

                    // Skip empty lines
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    try
                    {
                        var student = ParseStudentFromLine(line, lineNumber);
                        students.Add(student);
                    }
                    catch (Exception ex) when (ex is GradingSystem.Exceptions.MissingFieldException || ex is InvalidScoreFormatException)
                    {
                        // Re-throw with line number context
                        throw new Exception($"Error on line {lineNumber}: {ex.Message}", ex);
                    }
                }
            }

            return students;
        }

        /// <summary>
        /// Writes a formatted report of student results to a file
        /// </summary>
        /// <param name="students">List of students to include in the report</param>
        /// <param name="outputFilePath">Path where the report will be written</param>
        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using (var writer = new StreamWriter(outputFilePath))
            {
                writer.WriteLine("=== Student Grade Report ===");
                writer.WriteLine($"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                writer.WriteLine($"Total Students: {students.Count}");
                writer.WriteLine(new string('=', 50));
                writer.WriteLine();

                foreach (var student in students.OrderBy(s => s.Id))
                {
                    writer.WriteLine($"{student.FullName} (ID: {student.Id}): Score = {student.Score}, Grade = {student.GetGrade()}");
                }

                writer.WriteLine();
                writer.WriteLine(new string('=', 50));

                // Add grade distribution summary
                WriteGradeDistribution(writer, students);
            }
        }

        /// <summary>
        /// Parses a single line of student data
        /// </summary>
        /// <param name="line">The line to parse</param>
        /// <param name="lineNumber">Current line number for error reporting</param>
        /// <returns>A Student object</returns>
        /// <exception cref="GradingSystem.Exceptions.MissingFieldException">Thrown if required fields are missing</exception>
        /// <exception cref="InvalidScoreFormatException">Thrown if score format is invalid</exception>
        private Student ParseStudentFromLine(string line, int lineNumber)
        {
            var fields = line.Split(',');

            // Validate number of fields
            if (fields.Length != 3)
            {
                throw new GradingSystem.Exceptions.MissingFieldException($"Expected 3 fields (ID, Name, Score) but found {fields.Length}. Line content: '{line}'");
            }

            // Trim whitespace from all fields
            for (int i = 0; i < fields.Length; i++)
            {
                fields[i] = fields[i].Trim();
            }

            // Validate that no field is empty
            if (string.IsNullOrEmpty(fields[0]) || string.IsNullOrEmpty(fields[1]) || string.IsNullOrEmpty(fields[2]))
            {
                throw new GradingSystem.Exceptions.MissingFieldException("One or more required fields are empty or missing");
            }

            // Parse student ID
            if (!int.TryParse(fields[0], out int studentId))
            {
                throw new InvalidScoreFormatException($"Student ID '{fields[0]}' is not a valid integer");
            }

            // Parse score
            if (!int.TryParse(fields[2], out int score))
            {
                throw new InvalidScoreFormatException($"Score '{fields[2]}' is not a valid integer");
            }

            // Validate score range (optional validation)
            if (score < 0 || score > 100)
            {
                throw new InvalidScoreFormatException($"Score {score} is outside the valid range (0-100)");
            }

            return new Student(studentId, fields[1], score);
        }

        /// <summary>
        /// Writes grade distribution statistics to the report
        /// </summary>
        /// <param name="writer">StreamWriter to write to</param>
        /// <param name="students">List of students for statistics</param>
        private void WriteGradeDistribution(StreamWriter writer, List<Student> students)
        {
            writer.WriteLine("Grade Distribution:");

            var gradeGroups = students.GroupBy(s => s.GetGrade())
                                    .OrderBy(g => g.Key)
                                    .ToList();

            foreach (var group in gradeGroups)
            {
                var percentage = (double)group.Count() / students.Count * 100;
                writer.WriteLine($"  Grade {group.Key}: {group.Count()} students ({percentage:F1}%)");
            }

            // Calculate average score
            var averageScore = students.Average(s => s.Score);
            writer.WriteLine($"\nAverage Score: {averageScore:F2}");
        }
    }
}