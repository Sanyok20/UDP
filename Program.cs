using System.Net;
using System.Net.Sockets;
using System.Text;

namespace UDP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TcpListener server = new TcpListener(IPAddress.Any, 5000);
            server.Start();

            Console.WriteLine("Очікування першого гравця...");
            TcpClient player1 = server.AcceptTcpClient();
            Console.WriteLine("Перший гравець підключився.");

            Console.WriteLine("Очікування другого гравця...");
            TcpClient player2 = server.AcceptTcpClient();
            Console.WriteLine("Другий гравець підключився.");

            NetworkStream stream1 = player1.GetStream();
            NetworkStream stream2 = player2.GetStream();

            Send(stream1, "Гра починається!");
            Send(stream2, "Гра починається!");

            int score1 = 0;
            int score2 = 0;

            for (int round = 1; round <= 5; round++)
            {
                Send(stream1, $"Раунд {round}. Введіть хід : ");
                Send(stream2, $"Раунд {round}. Введіть хід : ");

                int move1 = int.Parse(Receive(stream1));
                int move2 = int.Parse(Receive(stream2));

                string result;

                if (move1 == move2)
                {
                    result = "Нічия";
                }
                else if ((move1 == 1 && move2 == 2) ||
                         (move1 == 2 && move2 == 3) ||
                         (move1 == 3 && move2 == 1))
                {
                    score1++;
                    result = "Переміг Гравець 1";
                }
                else
                {
                    score2++;
                    result = "Переміг Гравець 2";
                }

                string info = $"{result}\nРахунок : {score1} : {score2}";

                Send(stream1, info);
                Send(stream2, info);
            }

            string finalResult;

            if (score1 > score2)
                finalResult = "Переміг Гравець 1!";
            else if (score2 > score1)
                finalResult = "Переміг Гравець 2!";
            else
                finalResult = "Загальна нічия!";

            Send(stream1, finalResult);
            Send(stream2, finalResult);

            player1.Close();
            player2.Close();
            server.Stop();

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

