using System.Net.Sockets;
using System.Net;
using System.Text;

namespace marshrytizaziya_hw_server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            const int port = 9050;
            using UdpClient server = new UdpClient();
            server.EnableBroadcast = true;

            Console.WriteLine("Сервер розсилки повідомлень");

            while (true)
            {
                Console.Write("> ");
                string message = Console.ReadLine();

                byte[] data = Encoding.Unicode.GetBytes(message);
                IPEndPoint endpoint = new IPEndPoint(IPAddress.Broadcast, port);

                server.Send(data, data.Length, endpoint);
                Console.WriteLine("Повідомлення відправлено!");
            }
        }
    }
}
