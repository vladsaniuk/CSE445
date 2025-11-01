using System;
using System.Xml.Schema;
using System.Xml;
using Newtonsoft.Json;
using System.IO;
using System.Text;



/**
 * This template file is created for ASU CSE445 Distributed SW Dev Assignment 4.
 * Please do not modify or delete any existing class/variable/method names. However, you can add more variables and functions.
 * Uploading this file directly will not pass the autograder's compilation check, resulting in a grade of 0.
 * **/


namespace ConsoleApp1
{


    public class Program
    {
        public static string xmlURL = "https://<your-gh-pages-domain>/Hotels.xml";       // Q1.2
        public static string xmlErrorURL = "https://<your-gh-pages-domain>/HotelsErrors.xml"; // Q1.3
        public static string xsdURL = "https://<your-gh-pages-domain>/Hotels.xsd";        // Q1.1

        public static void Main(string[] args)
        {
            string result = Verification(xmlURL, xsdURL);
            Console.WriteLine(result);


            result = Verification(xmlErrorURL, xsdURL);
            Console.WriteLine(result);


            result = Xml2Json(xmlURL);
            Console.WriteLine(result);
        }

        // Q2.1
        public static string Verification(string xmlUrl, string xsdUrl)
        {
            try
            {
                // Create XML reader settings with XSD validation
                XmlReaderSettings settings = new XmlReaderSettings();
                settings.ValidationType = ValidationType.Schema;
                
                // Add the XSD schema for validation
                settings.Schemas.Add(null, xsdUrl);
                
                // StringBuilder to collect all validation errors and warnings
                System.Text.StringBuilder errorMessages = new System.Text.StringBuilder();
                
                // Attach validation event handler to capture errors
                settings.ValidationEventHandler += (sender, e) =>
                {
                    if (errorMessages.Length > 0)
                        errorMessages.AppendLine();
                    
                    string severity = e.Severity == XmlSeverityType.Error ? "Error" : "Warning";
                    
                    if (e.Exception != null && e.Exception.LineNumber > 0)
                    {
                        errorMessages.Append($"[{severity}] Line {e.Exception.LineNumber}, Pos {e.Exception.LinePosition}: {e.Message}");
                    }
                    else
                    {
                        errorMessages.Append($"[{severity}] {e.Message}");
                    }
                };
                
                // Create XML reader and validate by reading through the entire document
                using (XmlReader reader = XmlReader.Create(xmlUrl, settings))
                {
                    while (reader.Read())
                    {
                        // Reading through the document triggers validation
                    }
                }
                
                // Return result based on whether errors were found
                if (errorMessages.Length == 0)
                {
                    return "No errors are found";
                }
                else
                {
                    return errorMessages.ToString();
                }
            }
            catch (XmlException xmlEx)
            {
                // Handle XML well-formedness errors (e.g., missing closing tags)
                if (xmlEx.LineNumber > 0)
                {
                    return $"[Error] Line {xmlEx.LineNumber}, Pos {xmlEx.LinePosition}: {xmlEx.Message}";
                }
                else
                {
                    return $"[Error] {xmlEx.Message}";
                }
            }
            catch (Exception ex)
            {
                // Handle XSD loading errors, network errors, or other exceptions
                return ex.Message;
            }
        }

        public static string Xml2Json(string xmlUrl)
        {
            try
            {
                // Load XML document from the URL
                XmlDocument doc = new XmlDocument();
                doc.Load(xmlUrl);
                
                // Convert XML to JSON using Newtonsoft.Json with indented formatting
                string jsonText = JsonConvert.SerializeXmlNode(doc, Formatting.Indented);
                
                // The returned jsonText needs to be de-serializable by Newtonsoft.Json package. (JsonConvert.DeserializeXmlNode(jsonText))
                return jsonText;
            }
            catch (Exception ex)
            {
                // Handle XML loading errors, malformed XML, or network errors
                return ex.Message;
            }
        }
    }

}
