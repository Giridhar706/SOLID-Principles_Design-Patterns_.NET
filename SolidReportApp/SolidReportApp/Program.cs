using System;

namespace SolidReportApp

{
    class Program
    {
        static void Main()
        {

            Console.WriteLine("==== REPORT SYSTEM ====");
            Console.WriteLine("1. PDF Report");
            Console.WriteLine("2. Excel Report");
            Console.Write("Enter your choice: ");

            int choice = int.Parse(Console.ReadLine());

            IReport report;
            IReportFormatter formatter;

            if (choice == 1)
            {
                report = new PDFReport();
                formatter = new PDFFormatter();
            }
            else
            {
                report = new ExcelReport();
                formatter = new ExcelFormatter();
            }

            Console.Write("Enter file name: ");
            string fileName = Console.ReadLine();

            // Dependency Injection
            ReportService service = new ReportService(
                new ReportGenerator(),
                new ReportSaver(),
                formatter
            );

            service.ProcessReport(report, fileName);

            Console.WriteLine("Process Completed!");

            ReportTests.RunTests();
        }
    }
}
