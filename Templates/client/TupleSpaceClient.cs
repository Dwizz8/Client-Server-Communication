using System;
using System.IO;
using System.Net.Security;
using System.Net.Sockets;
using System.Text;
using System.Collections.Generic;

public class TupleSpaceClient
{
    public static void Main(string[] args)
    {
        // TODO:
        // 1. Check that exactly three command-line arguments were given:
        //      - server hostname
        //      - server port
        //      - input file
        //
        // 2. Convert the port number to an integer.
        // 3. Check that the input file exists.
        // 4. Connect to the server using TcpClient.
        // 5. Open the input file and read each request line.
        // 6. Convert each request into the short protocol form.
        // 7. Send the request to the server using the framed protocol.
        // 8. Read the framed response from the server.
        // 9. Print the original request and the server response.
        //
        // You may write extra helper methods if you want,
        // but they are not required.
        
        string serverHostName;
        int serverPort;
        string inputFile;
        
        if(args.Length != 3)
        {
            return;
        }

        serverHostName = args[0];
        serverPort = int.Parse(args[1]);
        inputFile = args[2];

        if(!File.Exists(inputFile))
        {
            Console.Error.WriteLine($"Error: file '{inputFile}' not found.");
            return;
        }

        TcpClient client = new TcpClient(serverHostName, serverPort);
        Console.WriteLine("Connected to the Server");

        NetworkStream stream = client.GetStream();
        StreamReader sReader = new StreamReader(inputFile);
        StreamReader reader = new StreamReader(stream);

        string line;
        while((line = sReader.ReadLine()) != null)
        {
            string[] parts = line.Split(' ');
            bool valid = false;
 
            if (line.Length <= 995 && parts.Length >= 2)
            {
                if ((parts[0] == "R" || parts[0] == "G") && parts.Length == 2)
                    valid = true;
                else if (parts[0] == "P" && parts.Length == 3 && int.TryParse(parts[2], out int val) && val >= 0)
                    valid = true;
            }

            if (!valid)
            {
                Console.Error.WriteLine($"Skipping invalid request: '{line}'");
                continue;   // spec: skip invalid lines and keep processing the rest
            }

            // 7. Send the request to the server using the framed protocol
            if (!SendRequest(stream, line))
            {
                Console.Error.WriteLine($"Failed to send request: '{line}'");
                continue;
            }

            string responseLine = reader.ReadLine();
            string response = responseLine.Substring(4);

            Console.WriteLine($"Request:  {line}");
            Console.WriteLine($"Response: {response}");
            Console.WriteLine();
        }

        sReader.Close();
        client.Close();
    }



    private static bool SendRequest(NetworkStream stream, string requestBody)
    {
        // TODO:
        // 1. Frame the message as "NNN body".
        // 2. Convert it to ASCII bytes.
        // 3. Write it to the stream.
        // 4. Flush the stream.
        // 5. Return true if successful, otherwise false.
        try
        {
            string framed = $"{requestBody.Length:D3} {requestBody}\n";
            byte[] sendBytes = Encoding.ASCII.GetBytes(framed);
            stream.Write(sendBytes, 0, sendBytes.Length);
            stream.Flush();
            return true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Network error: {ex.Message}");
            return false;
        }
    }
}