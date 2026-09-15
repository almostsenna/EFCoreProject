using System;
using System.IO;
using System.Net;

namespace NP_FTP


{
    internal class Program
    {
        static void Main()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Enter FTP server address: ");
            string host = Console.ReadLine().Trim();

            if (!host.StartsWith("ftp://", StringComparison.OrdinalIgnoreCase))
            {
                host = "ftp://" + host;
            }

            Console.Write("Enter login: ");
            string username = Console.ReadLine().Trim();

            Console.Write("Enter password: ");
            string password = Console.ReadLine().Trim();
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\nChoose an option:");
                Console.WriteLine("1. List files");
                Console.WriteLine("2. Download file");
                Console.WriteLine("3. Upload file");
                Console.WriteLine("4. Exit");

                string choice = Console.ReadLine().Trim();

                switch (choice)
                {
                    case "1":
                        ListFiles(host, username, password);
                        break;

                    case "2":
                        DownloadFile(host, username, password);
                        break;

                    case "3":
                        UploadFile(host, username, password);
                        break;

                    case "4":
                        return;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }


        static void ListFiles(string host, string username, string password)
        {
            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(host);
                request.Method = WebRequestMethods.Ftp.ListDirectory;
                request.Credentials = new NetworkCredential(username, password);

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (Stream responseStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(responseStream))
                {
                    Console.WriteLine("\n List of files on server:");
                    Console.WriteLine(reader.ReadToEnd());
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
            }


        }

        static void DownloadFile(string host, string username, string password)
        {
            Console.Write("Enter the name of the file to download: ");
            string remoteFilename = Console.ReadLine().Trim();
            try
            {
                string fileUrl = host.TrimEnd('/') + "/" + remoteFilename;
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(fileUrl);
                request.Method = WebRequestMethods.Ftp.DownloadFile;
                request.Credentials = new NetworkCredential(username, password);

                request.UsePassive = false;
                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (Stream responseStream = response.GetResponseStream())
                using (FileStream fileStream = new FileStream(remoteFilename, FileMode.Create))
                {
                    responseStream.CopyTo(fileStream);
                    string fullPath = Path.GetFullPath(remoteFilename);
                    Console.WriteLine($"File downloaded to: {fullPath}");
                }
            }
            catch (WebException e)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(e.Message);
            }

        }

        static void UploadFile(string host, string username, string password)
        {
            Console.Write("Enter the path of the file to upload: ");
            string localFilePath = Console.ReadLine().Trim();

            if (!File.Exists(localFilePath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("File does not exist.");
                return;
            }

            string fileName = Path.GetFileName(localFilePath);

            try
            {
                string fileUrl = host.TrimEnd('/') + "/" + fileName;

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(fileUrl);
                request.Method = WebRequestMethods.Ftp.UploadFile;
                request.Credentials = new NetworkCredential(username, password);

                byte[] fileContents = File.ReadAllBytes(localFilePath);
                request.ContentLength = fileContents.Length;

                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(fileContents, 0, fileContents.Length);
                }

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    Console.WriteLine(
                        $"Upload File Complete, status {response.StatusDescription}");
                }
            }
            catch (WebException e)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(e.Message);
            }
        }
    }
}