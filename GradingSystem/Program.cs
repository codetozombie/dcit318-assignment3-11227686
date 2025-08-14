using GradingSystem;

namespace GradingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== School Grading System ===\n");

            var gradingApp = new GradingApp();

            // Define file paths
            string inputFilePath = "students_input.txt";
            string outputFilePath = "grade_report.txt";

            // Create a sample input file for demonstration
            Console.WriteLine("Creating sample input file...");
            gradingApp.CreateSampleInputFile(inputFilePath);
            Console.WriteLine();

            // Run the grading system
            gradingApp.Run(inputFilePath, outputFilePath);

            Console.WriteLine("\n=== Testing Exception Handling ===\n");

            // Test with missing file
            Console.WriteLine("1. Testing with non-existent file...");
            gradingApp.Run("non_existent_file.txt", "test_output.txt");
            Console.WriteLine();

            // Create files to test various error scenarios
            TestErrorScenarios(gradingApp);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        /// <summary>
        /// Creates test files with various error conditions to demonstrate exception handling
        /// </summary>
        /// <param name="gradingApp">The grading application instance</param>
        static void TestErrorScenarios(GradingApp gradingApp)
        {
            // Test invalid score format
            Console.WriteLine("2. Testing with invalid score format...");
            try
            {
                using (var writer = new StreamWriter("invalid_score.txt"))
                {
                    writer.WriteLine("101, Alice Smith, ABC");
                    writer.WriteLine("102, Bob Johnson, 85");
                }
                gradingApp.Run("invalid_score.txt", "test_output2.txt");
            }
            catch
            {
                // Exception already handled in gradingApp.Run
            }
            Console.WriteLine();

            // Test missing fields
            Console.WriteLine("3. Testing with missing fields...");
            try
            {
                using (var writer = new StreamWriter("missing_fields.txt"))
                {
                    writer.WriteLine("101, Alice Smith");
                    writer.WriteLine("102, Bob Johnson, 85");
                }
                gradingApp.Run("missing_fields.txt", "test_output3.txt");
            }
            catch
            {
                // Exception already handled in gradingApp.Run
            }
            Console.WriteLine();

            // Test with score out of range
            Console.WriteLine("4. Testing with score out of range...");
            try
            {
                using (var writer = new StreamWriter("invalid_range.txt"))
                {
                    writer.WriteLine("101, Alice Smith, 150");
                    writer.WriteLine("102, Bob Johnson, 85");
                }
                gradingApp.Run("invalid_range.txt", "test_output4.txt");
            }
            catch
            {
                // Exception already handled in gradingApp.Run
            }
        }
    }
}