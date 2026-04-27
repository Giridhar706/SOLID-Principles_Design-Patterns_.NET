using System;
using System.IO;

namespace SolidReportApp
{
    //ISP: This interface only contains what is needed → no extra methods
    public interface IReport
    {
        string GetContent();
    }

    //LSP: Base class for all reports
    public abstract class Report : IReport
    {
        public abstract string GetContent();
    }

    // PDF report implementation
    public class PDFReport : Report
    {
        public override string GetContent()
        {
            return "PDF Report Content Generated";
        }
    }

    // Excel report implementation
    public class ExcelReport : Report
    {
        public override string GetContent()
        {
            return "Excel Report Content Generated";
        }
    }

    //OCP: Formatter interface → new formats can be added without modifying existing code
    public interface IReportFormatter
    {
        string Format(string content);
    }

    public class PDFFormatter : IReportFormatter
    {
        public string Format(string content)
        {
            return "[PDF FORMAT] " + content;
        }
    }

    public class ExcelFormatter : IReportFormatter
    {
        public string Format(string content)
        {
            return "[EXCEL FORMAT] " + content;
        }
    }

    //SRP: Only responsible for generating report content
    public class ReportGenerator
    {
        public string Generate(IReport report)
        {
            return report.GetContent();
        }
    }

    // Only responsible for saving report
    public class ReportSaver
    {
        public void Save(string content, string fileName)
        {
            File.WriteAllText(fileName, content);
            Console.WriteLine("Report saved successfully in file: " + fileName);
        }
    }

    //DIP: High-level class depends on abstractions, not concrete classes
    public class ReportService
    {
        private readonly ReportGenerator generator;
        private readonly ReportSaver saver;
        private readonly IReportFormatter formatter;

        public ReportService(ReportGenerator generator, ReportSaver saver, IReportFormatter formatter)
        {
            this.generator = generator;
            this.saver = saver;
            this.formatter = formatter;
        }

        public void ProcessReport(IReport report, string fileName)
        {
            string content = generator.Generate(report);
            string formatted = formatter.Format(content);
            saver.Save(formatted, fileName);
        }
    }
}
