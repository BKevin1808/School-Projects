using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace TestingAlgos
{
    internal class ManageArray
    {
        public static int temp = 10000;
        public static int[] array = new int[temp];

        SortAlgos Sort = new SortAlgos();
        public Stopwatch stopwatch = new Stopwatch();

        Random random = new Random();
        int Zufallszahl;
        int ElapsedTimeMin = 0;
        int ElapsedTimeSec = 0;
        int ElapsedTimeMilliSec = 0;


        //private int[] arrayCopy1 = new int[temp];
        //private int[] arrayCopy2 = new int[temp];
        //private int[] arrayCopy3 = new int[temp];
        //private int[] arrayCopy4 = new int[temp];
        //private int[] arrayCopy5 = new int[temp];
        //private int[] arrayCopy6 = new int[temp];
        //private int[] arrayCopy7 = new int[temp];
        //private int[] arrayCopy8 = new int[temp];
        //private int[] arrayCopy9 = new int[temp];
        //private int[] arrayCopy10 = new int[temp];


        public void Generieren()
        {
            int elapsedTime;
            int elapsedTimeLength;
            int einheitLength;

            string einheit = string.Empty;
            



            stopwatch.Start();

            int PaddingRoofDeco = (Console.WindowWidth - "╔═════════════════════════════════════════════════╗".Length) / 2;
            Console.Write("\n\n" + new string(' ', PaddingRoofDeco) + "╔═════════════════════════════════════════════════╗");

            int PaddingRoofText = (Console.WindowWidth - "║   Die Generierung der Zahlen wurde gestartet..  ║".Length) / 2;
            Console.Write("\n" + new string(' ', PaddingRoofText) + "║  Die Generierung der Zahlen wurde gestartet..   ║");

            int PaddingRoofEndDeco = (Console.WindowWidth - "╚═════════════════════════╥═══════════════════════╝".Length) / 2;
            Console.Write("\n" + new string(' ', PaddingRoofEndDeco) + "╚════════════════════════╥════════════════════════╝");

            int FollowUp1 = (Console.WindowWidth - "║".Length) / 2;
            Console.Write("\n" + new string(' ', FollowUp1) + "║");
            Console.Write("\n" + new string(' ', FollowUp1) + "║");

            int PaddingEndRoofDeco = (Console.WindowWidth - "╔════════════════╨══════════════════╗".Length) / 2;
            Console.Write("\n" + new string(' ', PaddingEndRoofDeco) + "╔═════════════════╨═════════════════╗");




            
            HashSet<int> generatedNumbers = new HashSet<int>();
            for (int i = 0; i < temp - 1; i++)
            {
                do
                {
                    Zufallszahl = random.Next(1, temp);
                } while (!generatedNumbers.Add(Zufallszahl)); // Wenn es nicht gelingt die Zahl
                //while (array.Contains(Zufallszahl));        // rein zu machen, dann kommt
                                                              // "false" als Antwort
               
                array[i] = Zufallszahl;
            }

            stopwatch.Stop();






            // Zeit wird umgerechnet, in min - sec - ms 
            if (stopwatch.ElapsedMilliseconds >= 60000)
            {
                ElapsedTimeMin = Convert.ToInt32(stopwatch.ElapsedMilliseconds) / 60000;

                elapsedTime = ElapsedTimeMin;
                elapsedTimeLength = Convert.ToString(elapsedTime).Length;
                einheit = "min";
                einheitLength = einheit.Length;
            }
            else if (stopwatch.ElapsedMilliseconds >= 1000)
            {
                ElapsedTimeSec = Convert.ToInt32(stopwatch.ElapsedMilliseconds) / 1000;

                elapsedTime = ElapsedTimeSec;
                elapsedTimeLength = Convert.ToString(elapsedTime).Length;
                einheit = "sec";
                einheitLength = einheit.Length;
            }
            else
            {
                elapsedTime = Convert.ToInt32(stopwatch.ElapsedMilliseconds);
                elapsedTimeLength = Convert.ToString(elapsedTime).Length;
                einheit = "ms";
                einheitLength = einheit.Length;
            }


            // Automatisierung der mittigen Ausgabe
            //═
            int totalLength = 35;
            int totalBlankLength = 41;
            int padding = (totalLength - elapsedTimeLength - einheitLength) / 2;
            //int PaddingElapsedGenTime = (Console.WindowWidth - $"║beendet in: {ElapsedTimeSec}.{ElapsedTimeMilliSec}s║".Length) / 2;
            //Console.Write("\n" + new string('═', padding) + $"║beendet in: {ElapsedTimeSec}.{ElapsedTimeMilliSec}s║");

            string paddedGenTime = new string(' ', padding) + elapsedTime + einheit + new string(' ', totalLength - elapsedTimeLength - padding - einheitLength);
            Console.Write("\n" + new string('═', totalBlankLength) + $"║{paddedGenTime}║" + new string('═', totalBlankLength));










            //if (stopwatch.ElapsedMilliseconds >= 60000)
            //{
            //    ElapsedTimeMin = Convert.ToInt32(stopwatch.ElapsedMilliseconds) / 60000;
            //    ElapsedTimeSec = Convert.ToInt32(stopwatch.ElapsedMilliseconds) / 1000;
            //    ElapsedTimeMilliSec = Convert.ToInt32(stopwatch.ElapsedMilliseconds) / 100;

            //    int PaddingElapsedGenTime = (Console.WindowWidth - $"════════════════════════════════════════║         beendet in: {ElapsedTimeMin}.{ElapsedTimeSec}min          ║════════════════════════════════════════".Length) / 2;
            //    Console.Write("\n" + new string(' ', PaddingElapsedGenTime) + $"║ beendet in: {ElapsedTimeMin}.{ElapsedTimeSec}min ║");
            //}
            //else if (stopwatch.ElapsedMilliseconds >= 1000)
            //{
            //    ElapsedTimeSec = Convert.ToInt32(stopwatch.ElapsedMilliseconds) / 1000;
            //    ElapsedTimeMilliSec = Convert.ToInt32(stopwatch.ElapsedMilliseconds) / 100;

            //    int PaddingElapsedGenTime = (Console.WindowWidth - $"════════════════════════════════════════║         beendet in: {ElapsedTimeSec}.{ElapsedTimeMilliSec}s          ║════════════════════════════════════════".Length) / 2;
            //    Console.Write("\n" + new string(' ', PaddingElapsedGenTime) + $"════════════════════════════════════════║         beendet in: {ElapsedTimeSec}.{ElapsedTimeMilliSec}s         ║════════════════════════════════════════");
            //}
            //else
            //{
            //    if (stopwatch.ElapsedMilliseconds < 10)
            //    {
            //        int PaddingElapsedGenTime = (Console.WindowWidth - $"════════════════════════════════════════║          beendet in: {stopwatch.ElapsedMilliseconds}ms           ║════════════════════════════════════════".Length) / 2;
            //        Console.Write("\n" + new string(' ', PaddingElapsedGenTime) + $"════════════════════════════════════════║          beendet in: {stopwatch.ElapsedMilliseconds}ms          ║════════════════════════════════════════");
            //    }
            //    else if (stopwatch.ElapsedMilliseconds < 100)
            //    {
            //        int PaddingElapsedGenTime = (Console.WindowWidth - $"════════════════════════════════════════║          beendet in: {stopwatch.ElapsedMilliseconds}ms          ║════════════════════════════════════════".Length) / 2;
            //        Console.Write("\n" + new string(' ', PaddingElapsedGenTime) + $"════════════════════════════════════════║          beendet in: {stopwatch.ElapsedMilliseconds}ms         ║════════════════════════════════════════");
            //    }
            //    else
            //    {
            //        int PaddingElapsedGenTime = (Console.WindowWidth - $"════════════════════════════════════════║          beendet in: {stopwatch.ElapsedMilliseconds}ms         ║════════════════════════════════════════".Length) / 2;
            //        Console.Write("\n" + new string(' ', PaddingElapsedGenTime) + $"════════════════════════════════════════║          beendet in: {stopwatch.ElapsedMilliseconds}ms        ║════════════════════════════════════════");
            //    }
            //}

            //int PaddingEndBottomDeco = (Console.WindowWidth - "╚═══════════════════════════════════╝".Length) / 2;
            //Console.Write("\n" + new string(' ', PaddingEndBottomDeco) + "╚═══════════════════════════════════╝\n");
        }




        //public void CopyArrays()
        //{
        //    array.CopyTo(arrayCopy1, 0);
        //    array.CopyTo(arrayCopy2, 0);
        //    array.CopyTo(arrayCopy3, 0);
        //    array.CopyTo(arrayCopy4, 0);
        //    array.CopyTo(arrayCopy5, 0);
        //    array.CopyTo(arrayCopy6, 0);
        //    array.CopyTo(arrayCopy7, 0);
        //    array.CopyTo(arrayCopy8, 0);
        //    array.CopyTo(arrayCopy9, 0);
        //    array.CopyTo(arrayCopy10, 0);
        //}






        public void AusgabeKonsole()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Generieren();
            //CopyArrays();

            int PaddingDauer = (Console.WindowWidth - "Dauer:".Length) / 2;
            Console.Write("\n\n\n" + new string(' ', PaddingDauer) + "Dauer:\n");


            Sort.Init();
            
        }
    }
}
