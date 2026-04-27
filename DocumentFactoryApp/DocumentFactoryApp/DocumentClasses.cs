using System;

namespace DocumentFactoryApp
{
    //Factory Pattern: This interface defines a common method for all document types
    public interface IDocument
    {
        void Open();
    }

    // Concrete class for PDF document
    public class PDFDocument : IDocument
    {
        public void Open()
        {
            Console.WriteLine("Opening PDF Document...");
        }
    }

    // Concrete class for Word document
    public class WordDocument : IDocument
    {
        public void Open()
        {
            Console.WriteLine("Opening Word Document...");
        }
    }

    //Factory class: This class creates objects without exposing creation logic
    public class DocumentFactory
    {
        public static IDocument CreateDocument(string type)
        {
            if (type.ToLower() == "pdf")
                return new PDFDocument();

            else if (type.ToLower() == "word")
                return new WordDocument();

            else
                return null;
        }
    }
}