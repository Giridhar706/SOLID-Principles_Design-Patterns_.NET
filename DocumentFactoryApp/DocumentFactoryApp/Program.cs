using System;

namespace DocumentFactoryApp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("==== DOCUMENT FACTORY SYSTEM ====");
            Console.Write("Enter document type (pdf/word): ");

            string type = Console.ReadLine();

            // Using Factory Pattern
            IDocument document = DocumentFactory.CreateDocument(type);

            if (document != null)
            {
                document.Open();
            }
            else
            {
                Console.WriteLine("Invalid document type!");
            }

            Console.WriteLine("Process Completed!");
        }
    }
}
