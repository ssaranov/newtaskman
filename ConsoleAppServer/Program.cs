using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.IO;

namespace ConsoleAppServer
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 5000);
            listener.Start();

            Console.WriteLine(" Async Server started on port 5000");
            while (true)
            {
                TcpClient client =  listener.AcceptTcpClient();
                //Task.Run(() => HandleClient(client));
                _ = HandleClientAsync(client);
            }
        }

        static async Task HandleClientAsync(TcpClient client)
        {
            //try
            //{
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream))
                using (StreamWriter writer = new StreamWriter(stream) { AutoFlush = true })
                {
                    while (true)
                    {
                        string request = await reader.ReadLineAsync();

                        if (request == null)
                        {
                            Console.WriteLine("Клиент отлючился");
                            break;
                        }

                        if (request.StartsWith("LOGIN"))
                        {
                            string[] parts = request.Split('|');
                            string result = await AuthService.LoginAsync(parts[1], parts[2]);
                            await writer.WriteLineAsync(result);
                        }
                    }
                }
            }
            //catch (IOException)
            //{
            //    Console.WriteLine("Клиент отключён");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Server error: {ex.Message}");
            //}
            //finally
            //{
            //    client.Close();
            //}
        }
    }

