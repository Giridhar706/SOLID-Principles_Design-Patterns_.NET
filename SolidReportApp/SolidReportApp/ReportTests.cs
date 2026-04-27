using System;

namespace SolidReportApp
{
    public class ReportTests
    {
        public static void RunTests()
        {
            Console.WriteLine("\n=== Running Tests ===");

            // Test 1: PDF Report generation
            IReport pdf = new PDFReport();
            if (pdf.GetContent().Contains("PDF"))
                Console.WriteLine("PDF Report Test Passed");
            else
                Console.WriteLine("PDF Report Test Failed");

            // Test 2: Excel Report generation
            IReport excel = new ExcelReport();
            if (excel.GetContent().Contains("Excel"))
                Console.WriteLine("Excel Report Test Passed");
            else
                Console.WriteLine("Excel Report Test Failed");

            // Test 3: Formatter test
            IReportFormatter formatter = new PDFFormatter();
            string result = formatter.Format("Test");
            if (result.Contains("PDF"))
                Console.WriteLine("Formatter Test Passed");
            else
                Console.WriteLine("Formatter Test Failed");

            Console.WriteLine("=== Testing Completed ===\n");
        }
    }
}