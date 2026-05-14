using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;

public class TupleSpaceServer
{

    #region  Global Variables

    private static readonly Dictionary<string, string> tupleSpace = new Dictionary<string, string>();
    private static readonly object stateLock = new object();

    private static int totalClients = 0;
    private static int totalOperations = 0;
    private static int readCount = 0;
    private static int getCount = 0;
    private static int putCount = 0;
    private static int errorCount = 0;

    #endregion

    #region Getters and Setters
    #endregion
    
    public static void Main(string[] args)
    {
        // TODO:
        // Check that exactly one command-line argument was given.
        // Convert it to an integer port number.
        // Check that the port is in the range 50000 to 59999.
        // If invalid, print:
        //      Usage: mono TupleSpaceServer.exe <port>
        //    and stop.
        if(args.Length != 1)
        {
            Console.WriteLine("Usage: mono TupleSpaceServer.exe <port>");
            return;
        }

        if (!int.TryParse(args[0], out int portNum))
        {
            Console.WriteLine("Usage: mono TupleSpaceServer.exe <port>");
            return;
        }

        if(portNum < 50000 || portNum > 59999)
        {
            Console.WriteLine("Usage: mono TupleSpaceServer.exe <port>");
            return;
        }
    

        // Create and start a TCP listener on the port.
        // Start a background thread that runs PrintStatsLoop().

        TcpListener listener = new TcpListener(IPAddress.Any, portNum);
        listener.Start();
        Console.WriteLine($"Server listening on port {portNum}.");

        Thread statsThread = new Thread(PrintStatsLoop);
        statsThread.Start();


        // STAGE 1:
        // Accept one client connection.
        // Increase totalClients safely.
        // Create a worker thread for that client.
        // Pass the accepted TcpClient into the worker thread.
        // Wait for the worker thread to finish.
        

        // TcpClient client = listener.AcceptTcpClient();
        // lock (stateLock)
        // {
        //     totalClients++;    
        // }

        // Thread workerThread = new Thread(TupleSpaceWorker.HandleClient);
        // workerThread.Start(client);
        // workerThread.Join();
    
        // STAGE 2:
        // Change the server so it accepts clients in a loop.
        // Start a new worker thread for each client.
        // Do not wait immediately for each worker thread.

        while(true)
        {
            TcpClient client = listener.AcceptTcpClient();
            lock (stateLock)
            {
                totalClients++;
            }

            Thread workerThread = new Thread(TupleSpaceWorker.HandleClient);
            workerThread.Start(client);
        }
        
    }

    public static string HandleRequest(string requestBody)
    {
        // TODO:
        // Parse the request body.
        // Work out whether the request is READ, GET, or PUT.
        // Access tupleSpace.
        // Update the counters.
        // Return the correct response string.
        // When multiple worker threads are running, shared state must be protected.

        string[] parts = requestBody.Split(' ');
        string op = parts[0];
        string key = parts.Length >= 2 ? parts[1] : "";

        lock(stateLock)
        {   
            if(op == "R")
            {
                if (tupleSpace.ContainsKey(key))
                {
                    totalOperations++;
                    readCount++;
                    return $"OK {key} {tupleSpace[key]}";
                }
                errorCount++;
                return $"ERR {key} does not exist";
            }
            else if (op == "G")
            {
                if (tupleSpace.ContainsKey(key))
                {
                    totalOperations++;
                    getCount++;
                    int value = int.Parse(tupleSpace[key]);
                    tupleSpace.Remove(key);
                    return $"OK {key} {value}";
                }
                errorCount++;
                return $"ERR {key} does not exist";
            }
            else if (op == "P")
            {
                int value = int.Parse(parts[2]);
                if (tupleSpace.ContainsKey(key))
                {
                    errorCount++;
                    return $"ERR {key} already exists";
                }
                totalOperations++;
                putCount++;
                tupleSpace[key] = value.ToString();
                return $"OK {key} {value}";
            }
 
            errorCount++;
            return $"ERR unknown operation {op}";
        }
    }

    private static void PrintStatsLoop()
    {
        while (true)
        {
            Thread.Sleep(10000);
            PrintStats();
        }
    }

    private static void PrintStats()
    {
        // TODO:
        // Print the current tuple space statistics.
        // This method should read shared data safely.
        
        int tupleSize = 0;
        double avgTupleSize = 0;
        int keySize = 0;
        double avgKeySize = 0;
        int valueSize = 0;
        double avgValueSize = 0;

        lock (stateLock)
        {
            int count = tupleSpace.Count;

            foreach(KeyValuePair<string, string> tuple in tupleSpace)
            {
                valueSize += tuple.Value.Length;
                keySize += tuple.Key.Length;
                tupleSize += tuple.Value.Length + tuple.Key.Length;
            }

            if(count != 0)
            {
                avgTupleSize = (double)tupleSize / count;
                avgKeySize = (double)keySize / count;
                avgValueSize = (double)valueSize / count;  
            }

            Console.WriteLine("--- Tuple Space Stats ---");
            Console.WriteLine("Tuples: " + count);
            Console.WriteLine("Avg Tuple Size: " + avgTupleSize.ToString("F2"));
            Console.WriteLine("Avg Key Size: " + avgKeySize.ToString("F2"));
            Console.WriteLine("Avg Value Size :" + avgValueSize.ToString("F2"));
            Console.WriteLine("Clients: " + totalClients);
            Console.WriteLine("Operations: " + totalOperations);
            Console.WriteLine("READs: " + readCount);
            Console.WriteLine("GETs: " + getCount);
            Console.WriteLine("PUTs: " + putCount);
            Console.WriteLine("Errors: " + errorCount);
            Console.WriteLine();
        }
    }
}