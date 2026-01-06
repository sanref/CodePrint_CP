using System;
using Microsoft.Win32;
using Volartec.Framework.Globalization;
using System.IO;
using System.Diagnostics;

namespace Volartec.Framework.Common.Util
{
    public class PDFHelper
    {
        public static void Print(string filePath, string printerName)
        {
            // Set Acrobat Reader EXE
            PdfFilePrinter.AdobeReaderPath = GetAcrobatPath();
            PdfFilePrinter printer = new PdfFilePrinter(filePath, printerName);
            printer.Print();
        }

        public static string GetAcrobatPath()
        {
            RegistryKey adobeKey = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\App Paths\AcroRd32.exe");
            if (adobeKey != null)
                return adobeKey.GetValue("").ToString();

            adobeKey = Registry.LocalMachine.OpenSubKey(@"Software\Classes\acrobat\shell\open\command");
            if (adobeKey != null)
            {
                string value = adobeKey.GetValue("").ToString();
                if (!value.EndsWith(".exe"))
                    value = value.Substring(0, value.IndexOf(".exe") + 4).Replace("\"", "");
                return value;
            }

            //It is impossible to continue.\n\nAcrobat Reader or Acrobat Professional was not found in your computer.\n\nPlease install Acrobat Reader or contact your system administrator.
            throw new Exception(ResourceHelper.Exceptions["PDFHelper_GetAcrobatPath_Error"]);
        }

    }

    public class PdfFilePrinter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PdfFilePrinter"/> class.
        /// </summary>
        public PdfFilePrinter()
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfFilePrinter"/> class.
        /// </summary>
        /// <param name="pdfFileName">Name of the PDF file.</param>
        public PdfFilePrinter(string pdfFileName)
        {
            PdfFileName = pdfFileName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfFilePrinter"/> class.
        /// </summary>
        /// <param name="pdfFileName">Name of the PDF file.</param>
        /// <param name="printerName">Name of the printer.</param>
        public PdfFilePrinter(string pdfFileName, string printerName)
        {
            _pdfFileName = pdfFileName;
            _printerName = printerName;
        }

        /// <summary>
        /// Gets or sets the name of the PDF file to print.
        /// </summary>
        public string PdfFileName
        {
            get { return _pdfFileName; }
            set { _pdfFileName = value; }
        }
        string _pdfFileName;

        /// <summary>
        /// Gets or sets the name of the printer. A typical name looks like '\\myserver\HP LaserJet PCL5'.
        /// </summary>
        /// <value>The name of the printer.</value>
        public string PrinterName
        {
            get { return _printerName; }
            set { _printerName = value; }
        }
        string _printerName;

        /// <summary>
        /// Gets or sets the working directory.
        /// </summary>
        public string WorkingDirectory
        {
            get { return _workingDirectory; }
            set { _workingDirectory = value; }
        }
        string _workingDirectory;

        /// <summary>
        /// Prints the PDF file.
        /// </summary>
        public void Print()
        {
            Print(-1);
        }

        /// <summary>
        /// Prints the PDF file.
        /// </summary>
        /// <param name="milliseconds">The number of milliseconds to wait for completing the print job.</param>
        public void Print(int milliseconds)
        {
            if (String.IsNullOrEmpty(_printerName))
                _printerName = _defaultPrinterName;

            if (String.IsNullOrEmpty(_adobeReaderPath))
                throw new InvalidOperationException("No full qualified path to AcroRd32.exe or Acrobat.exe is set.");

            if (String.IsNullOrEmpty(_printerName))
                throw new InvalidOperationException("No printer name set.");

            // Check whether file exists.
            string fqName;
            if (!string.IsNullOrEmpty(_workingDirectory))
                fqName = Path.Combine(_workingDirectory, _pdfFileName);
            else
                fqName = Path.Combine(Directory.GetCurrentDirectory(), _pdfFileName);
            if (!File.Exists(fqName))
                throw new InvalidOperationException(String.Format("The file {0} does not exist.", fqName));

            // TODO: Check whether printer exists.

            try
            {
                DoSomeVeryDirtyHacksToMakeItWork();

                //acrord32.exe /t          <- seems to work best
                //acrord32.exe /h /p       <- some swear by this version
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.FileName = _adobeReaderPath;
                string args = String.Format("/t \"{0}\" \"{1}\"", _pdfFileName, _printerName);
                //Debug.WriteLine(args);
                startInfo.Arguments = args;
                startInfo.CreateNoWindow = true;
                startInfo.ErrorDialog = false;
                startInfo.UseShellExecute = false;
                if (!String.IsNullOrEmpty(_workingDirectory))
                    startInfo.WorkingDirectory = _workingDirectory;

                Process process = Process.Start(startInfo);
                if (!process.WaitForExit(milliseconds))
                {
                    // Kill Adobe Reader/Acrobat
                    process.Kill();
                }
            }
            catch (Exception ex)
            {
                // ReSharper disable PossibleIntendedRethrow
                throw ex;
                // ReSharper restore PossibleIntendedRethrow
            }
        }

        /// <summary>
        /// For reasons only Adobe knows the Reader seams to open and shows the document instead of printing it
        /// when it was not already running.
        /// If you use PDFsharp and have any suggestions to circumvent this function, please let us know.
        /// </summary>
        void DoSomeVeryDirtyHacksToMakeItWork()
        {
            if (_runningAcro != null)
            {
                if (!_runningAcro.HasExited)
                    return;
                _runningAcro.Dispose();
                _runningAcro = null;
            }
            // Is any Adobe Reader/Acrobat running?
            Process[] processes = Process.GetProcesses();
            int count = processes.Length;
            for (int idx = 0; idx < count; idx++)
            {
                try
                {
                    Process process = processes[idx];
                    ProcessModule module = process.MainModule;

                    if (String.Compare(Path.GetFileName(module.FileName), Path.GetFileName(_adobeReaderPath), StringComparison.OrdinalIgnoreCase) == 0)
                    {
                        // Yes: Fine, we can print.
                        _runningAcro = process;
                        break;
                    }
                }
                catch { }
            }
            if (_runningAcro == null)
            {
                // No: Start an Adobe Reader/Acrobat.
                // If you are within ASP.NET, good luck...
                _runningAcro = Process.Start(_adobeReaderPath);
                if (_runningAcro != null)
                    _runningAcro.WaitForInputIdle();
            }
        }
        static Process _runningAcro;

        /// <summary>
        /// Gets or sets the Adobe Reader or Adobe Acrobat path.
        /// A typical name looks like 'C:\Program Files\Adobe\Adobe Reader 7.0\AcroRd32.exe'.
        /// </summary>
        static public string AdobeReaderPath
        {
            get { return _adobeReaderPath; }
            set { _adobeReaderPath = value; }
        }
        static string _adobeReaderPath;

        /// <summary>
        /// Gets or sets the name of the default printer. A typical name looks like '\\myserver\HP LaserJet PCL5'.
        /// </summary>
        static public string DefaultPrinterName
        {
            get { return _defaultPrinterName; }
            set { _defaultPrinterName = value; }
        }
        static string _defaultPrinterName;
    }

}
