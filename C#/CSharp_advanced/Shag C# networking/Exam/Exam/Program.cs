using System;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text;
using static System.Console;

namespace Exam
{
    class Program
    {
        public static void CreateTcpClient()
        {
            var hostname = Dns.GetHostName();
            IPHostEntry localhost = Dns.GetHostEntry(hostname);
            IPAddress localIPAddress = localhost.AddressList[0];
            IPEndPoint iPEndPoint = new IPEndPoint(localIPAddress, 13000);

            using TcpClient client = new();

            client.Connect(iPEndPoint);
            using NetworkStream stream = client.GetStream();

            var buffer = new byte[1024];
            int received = stream.Read(buffer);

            var message = Encoding.UTF8.GetString(buffer, 0, received);
            var reversed = new string(message.Reverse().ToArray());
            WriteLine("Message received: {0}", reversed);
        }
        public static void CreateTcpListener()
        {
            var hostname = Dns.GetHostName();
            IPHostEntry localhost = Dns.GetHostEntry(hostname);
            IPAddress localIPAddress = localhost.AddressList[0];
            IPEndPoint iPEndPoint = new(localIPAddress, 13000);

            TcpListener listener = new(iPEndPoint);

            try
            {
                listener.Start();
                using TcpClient handler = listener.AcceptTcpClient();
                using NetworkStream stream = handler.GetStream();

                WriteLine("Type message: ");
                var message = ReadLine();
                var dateTimeBytes = Encoding.UTF8.GetBytes(message);

                stream.Write(dateTimeBytes);

                WriteLine("Message sent: {0}", message);
            }
            finally
            {
                listener.Stop();
            }
        }

        public static void SerachInfoOnServer()
        {
            WriteLine("\nWrite your adress down: ");
            string adreas = ReadLine();
            HttpWebRequest httpWebRequest =
                WebRequest.CreateHttp(adreas);

            HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            WriteLine("\nCode: {0}, Description: {1}",
                (int)httpWebResponse.StatusCode, httpWebResponse.StatusDescription); 
            WriteLine("Method to response: " + httpWebResponse.Method);
            WriteLine("Response URI: " + httpWebResponse.ResponseUri);
            WriteLine("Protocol version: " + httpWebResponse.ProtocolVersion);
            WriteLine("Server: " + httpWebResponse.Server);
            WriteLine("Content type: " + httpWebResponse.ContentType);
            WriteLine("Content length: " + httpWebResponse.ContentLength);
            WriteLine("Content encoding: " + httpWebResponse.ContentEncoding);
            WriteLine("Last modified: " + httpWebResponse.LastModified);
            WriteLine("-----------------------");
            WriteLine("Headers: ");

            WebHeaderCollection headerCollection = httpWebResponse.Headers;
            foreach (var item in headerCollection)
                WriteLine(item);
            WriteLine("-----------------------");
            WriteLine("Cookies: ");
            CookieCollection cookieCollection = httpWebResponse.Cookies;
            foreach (var item in cookieCollection)
                WriteLine(item);
            WriteLine("-----------------------");

            httpWebResponse.Close();
        }

        public static void ReadPageWebURL()
        {
            WriteLine("\nWrite your adress down: ");
            string adreas = ReadLine();
            WebRequest request = WebRequest.Create(adreas);
            request.Credentials = CredentialCache.DefaultCredentials;
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            WriteLine("Status: {0} => {1}", response.StatusDescription, (int)response.StatusCode);
            Stream dataStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(dataStream);
            string responseFromServer = reader.ReadToEnd();

            WriteLine(responseFromServer);
            
            //Clear
            reader.Close();
            dataStream.Close();
            response.Close();
        }

        static void ReadFolderFromFTPServer()
        {
            FtpWebRequest
                request =
                (FtpWebRequest)WebRequest.Create(@"ftp://userftp%40bestprog.net@bestprog.net/");

            request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
            request.Credentials = new NetworkCredential(@"user@bestprog.net", @"xxxxxxxx");
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            Stream responseStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(responseStream);

            string s = reader.ReadToEnd();
            WriteLine("\n" + s);
            WriteLine("\nDirectory list complete, status: {0}\n", response.StatusDescription);

            // Close
            response.Close();
            reader.Close();
        }

        static void CreateMessageWithAttachment()
        {
            WriteLine("\nfrom who: ");
            string from = ReadLine();

            WriteLine("to who: ");
            string to = ReadLine();

            WriteLine("theme: ");
            string theme = ReadLine();

            WriteLine("message: ");
            string messagewrote = ReadLine();

            MailMessage message = new MailMessage(from, to, theme, messagewrote);

            // SmtpClient
            SmtpClient smtpClient = new SmtpClient();

            smtpClient.Credentials =
                new NetworkCredential("user@bestprog.net", @"QNNrcT2Ut3DFZb6YvGFU");
            smtpClient.Port = 587;
            smtpClient.Host = "mail.bestprog.net";
            smtpClient.UseDefaultCredentials = false;

            try
            {
                smtpClient.Send(message);
                WriteLine("\n-Message was sent-");
            }
            catch (Exception ex)
            {
                WriteLine(ex.Message);
            }
        }

        static void Main(string[] args)
        {
            bool programmWorking = true;

            while (programmWorking) {
                // Main Menu (Start Menu)
                WriteLine(
                    "\nSelect option:\n" +
                    "1. Demo Client/Server\n" +
                    "2. Get host info\n" +
                    "3. Read web-page by URL\n" +
                    "4. Display directory in FTP-server\n" +
                    "5. Send e-mail using SMTP-server\n" +
                    "6. Exit");
                // Read answer
                string option = ReadLine();
                try
                {
                    int intOption = int.Parse(option);
                    switch (intOption){
                        case 1:
                            Thread t2 = new Thread(CreateTcpListener);
                            Thread t1 = new Thread(CreateTcpClient);
                            t1.Start();
                            t2.Start();
                            t1.Join();
                            t2.Join();
                            break;
                        case 2:
                            SerachInfoOnServer();
                            break;
                        case 3:
                            ReadPageWebURL();
                            break;
                        case 4:
                            ReadFolderFromFTPServer();
                            break;
                        case 5:
                            CreateMessageWithAttachment();
                            break;
                        case 6:
                            programmWorking = false;
                            break;
                    }
                }
                catch (Exception ex) { WriteLine("Error"); }
            }
        }
    }
}
