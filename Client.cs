using System.Net.Sockets;
using System.Text;

namespace UDP
{
    internal class Client
    {
        static void Main(string[] args)
        {
            TcpClient client = new TcpClient();
            client.Connect("127.0.0.1", 5000);

            NetworkStream stream = client.GetStream();

            Console.WriteLine(Receive(stream));

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine(Receive(stream));

                Console.WriteLine("1 - Камінь");
                Console.WriteLine("2 - Ножиці");
                Console.WriteLine("3 - Папір");

                string move = Console.ReadLine()!;

                while (move != "1" && move != "2" && move != "3")
                {
                    Console.WriteLine("Помилка! Введіть 1, 2 або 3:");
                    move = Console.ReadLine()!;
                }

                Send(stream, move);

                Console.WriteLine(Receive(stream));
            }

            Console.WriteLine("Підсумок гри : ");
            Console.WriteLine(Receive(stream));

            client.Close();

            static void Send(NetworkStream stream, string message)
            {
                byte[] data = Encoding.UTF8.GetBytes(message);
                stream.Write(data, 0, data.Length);
            }

            static string Receive(NetworkStream stream)
            {
                byte[] data = new byte[1024];
                int bytes = stream.Read(data, 0, data.Length);
                return Encoding.UTF8.GetString(data, 0, bytes);
            }
        }
    }
}
