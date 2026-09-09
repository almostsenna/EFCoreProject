using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Client
{
    internal class Program
    {
        static Socket client = new Socket (AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        static string messageToServer = "";

        static void Main(string[] args)
        {

            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            if (args.Length == 0)
            {
                Console.WriteLine("[CLIENT] Enter client number");
                return;
            }

            IPAddress ip = IPAddress.Parse("127.0.0.1");
            IPEndPoint serverEP = new IPEndPoint(ip, 8888);

            messageToServer = $"Клієнт {args[0]}";

            Console.ForegroundColor = ConsoleColor.Yellow;

            try
            {
                Console.WriteLine("[CLIENT] connecting to server...");

                client.BeginConnect(
                    serverEP,
                    ConnectToServer,
                    null);

                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CLIENT] Error: {ex.Message}");
            }
        }

        static void ConnectToServer(IAsyncResult result)
        {
            try
            {
                client.EndConnect(result);

                Console.WriteLine("[CLIENT] connected to server");

                byte[] messageData = Encoding.UTF8.GetBytes(messageToServer);

                client.BeginSend(
                    messageData,
                    0,
                    messageData.Length,
                    SocketFlags.None,
                    SendMessage,
                    null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CLIENT] Error: {ex.Message}");
            }
        }

        static void SendMessage(IAsyncResult result)
        {
            try
            {
                client.EndSend(result);

                Console.WriteLine($"[CLIENT] Sent: {messageToServer}");

                byte[] buffer = new byte[1024];

                client.BeginReceive(
                    buffer,
                    0,
                    buffer.Length,
                    SocketFlags.None,
                    ReceiveResponse,
                    buffer);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CLIENT] Error: {ex.Message}");
            }
        }

        static void ReceiveResponse(IAsyncResult result)
        {
            try
            {
                byte[] buffer = (byte[])result.AsyncState!;

                int bytesReceived = client.EndReceive(result);

                string responseFromServer =
                    Encoding.UTF8.GetString(buffer, 0, bytesReceived);

                Console.WriteLine($"[CLIENT] Received: {responseFromServer}");

                client.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CLIENT] Error: {ex.Message}");
            }
        }
    }
}