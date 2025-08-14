using GradingSystem.Models;
using GradingSystem.Services;
using GradingSystem.Exceptions;

namespace GradingSystem
{
    /// <summary>
    /// Main application class for the grading system
    /// </summary>
    public class GradingApp
    {
        private readonly StudentResultProcessor _processor;

        public GradingApp()
        {
            _processor = new StudentResultProcessor();
        }

        /// <summary>
        /// Runs the grading system with the specified input and output file paths
        /// </summary>
        /// <param name="inputFilePath">Path to the input file containing student data</param>
        /// <param name="outputFilePath">Path where the report will be generated</param>
        public void Run(string inputFilePath, string outputFilePath)
        {
            Console.WriteLine("=== School Grading System ===\n");

            try
            {
                Console.WriteLine($"Reading student data from: {inputFilePath}");
                var students = _processor.ReadStudentsFromFile(inputFilePath);
                
                Console.WriteLine($"Successfully processed {students.Count} students.");
                
                Console.WriteLine($"Writing report to: {outputFilePath}");
                _processor.WriteReportToFile(students, outputFilePath);
                
                Console.WriteLine("Report generated successfully!");
                
                // Display summary to console
                DisplaySummary(students);
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"Error: Input file not found - {ex.Message}");
                Console.WriteLine("Please ensure the input file exists and the path is correct.");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"Error: Invalid score format - {ex.Message}");
                Console.WriteLine("Please ensure all scores are valid integers.");
            }
            catch (GradingSystem.Exceptions.MissingFieldException ex)
            {
                Console.WriteLine($"Error: Missing required field - {ex.Message}");
                Console.WriteLine("Please ensure each line has exactly 3 fields: ID, Name, Score.");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Error: Access denied - {ex.Message}");
                Console.WriteLine("Please check file permissions.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error occurred: {ex.Message}");
                Console.WriteLine("Please contact support if this issue persists.");
            }
        }

        /// <summary>
        /// Creates a sample input file for demonstration purposes
        /// </summary>
        /// <param name="filePath">Path where the sample file will be created</param>
        public void CreateSampleInputFile(string filePath)
        {
            try
            {
                using (var writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("101, Alice Smith, 95");
                    writer.WriteLine("102, Bob Johnson, 87");
                    writer.WriteLine("103, Carol Davis, 72");
                    writer.WriteLine("104, David Wilson, 68");
                    writer.WriteLine("105, Eva Brown, 54");
                    writer.WriteLine("106, Frank Miller, 41");
                    writer.WriteLine("107, Grace Taylor, 89");
                    writer.WriteLine("108, Henry Anderson, 76");
                }
                Console.WriteLine($"Sample input file created at: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating sample file: {ex.Message}");
            }
        }

        /// <summary>
        /// Displays a summary of processed students to the console
        /// </summary>
        /// <param name="students">List of students to summarize</param>
        private void DisplaySummary(List<Student> students)
        {
            Console.WriteLine("\n=== Processing Summary ===");
            Console.WriteLine($"Total students processed: {students.Count}");
            
            if (students.Count > 0)
            {
                var averageScore = students.Average(s => s.Score);
                Console.WriteLine($"Average score: {averageScore:F2}");
                
                var gradeDistribution = students.GroupBy(s => s.GetGrade())
                                              .OrderBy(g => g.Key)
                                              .ToList();
                
                Console.WriteLine("\nGrade Distribution:");
                foreach (var group in gradeDistribution)
                {
                    Console.WriteLine($"  Grade {group.Key}: {group.Count()} students");
                }
            }
        }
    }
}