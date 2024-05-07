namespace BinaryFileDemo;

class Program
{
    static void Main(string[] args)
    {
        string text = "'If debugging is the process of removing software bugs, then programming must be the process of putting them in.'\n― Edsger W. Dijkstra";
        int number = 576584;
        double number2 = 3.141592654;

        // write as a text file
        StreamWriter txtFileOut = new StreamWriter("quote.txt");
        using (txtFileOut)
        {
            //txtFileOut.WriteLine(text);
            txtFileOut.WriteLine(number);
            //txtFileOut.WriteLine(number2);
        }

        // write as a binary file
        FileStream stream = File.Open("quote.bin", FileMode.Create);
        BinaryWriter binFileOut = new BinaryWriter(stream);
        using (binFileOut)
        {
            //binFileOut.Write(text);
            binFileOut.Write(number);
            //binFileOut.Write(number2);
        }

        // read the binary file
        stream = File.Open("quote.bin", FileMode.Open);
        BinaryReader binFileIn = new BinaryReader(stream);
        int readData;
        using (binFileIn)
        {
            //readData = binFileIn.ReadString();
            readData = binFileIn.ReadInt32();

        }
        Console.WriteLine(readData);

    }
}

