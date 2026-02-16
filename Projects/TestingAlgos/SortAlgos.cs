using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestingAlgos
{
    public class SortAlgos
    {
        public Stopwatch stopwatch = new Stopwatch();

        int durchlauf = 0;
        int durchlaufTime = 0;
        int durchlaufTimeDeco = 0;
        int startedMergeSort = 0;

        int ElapsedTimeMin = 0;
        int ElapsedTimeSec = 0;
        int ElapsedTimeMilliSec = 0;

        int[] arrayCopy1;
        int[] arrayCopy2;
        int[] arrayCopy3;
        int[] arrayCopy4;
        int[] arrayCopy5;
        int[] arrayCopy6;
        int[] arrayCopy7;
        int[] arrayCopy8;
        int[] arrayCopy9;
        int[] arrayCopy10;

        public void Init()
        {
            InitArrayCopys();
            TimeOutAdvanced();
        }

        internal void InitArrayCopys()
        {
            arrayCopy1 = new int[ManageArray.temp];
            arrayCopy2 = new int[ManageArray.temp];
            arrayCopy3 = new int[ManageArray.temp];
            arrayCopy4 = new int[ManageArray.temp];
            arrayCopy5 = new int[ManageArray.temp];
            arrayCopy6 = new int[ManageArray.temp];
            arrayCopy7 = new int[ManageArray.temp];
            arrayCopy8 = new int[ManageArray.temp];
            arrayCopy9 = new int[ManageArray.temp];
            arrayCopy10 = new int[ManageArray.temp];

            ManageArray.array.CopyTo(arrayCopy1, 0);
            ManageArray.array.CopyTo(arrayCopy2, 0);
            ManageArray.array.CopyTo(arrayCopy3, 0);
            ManageArray.array.CopyTo(arrayCopy4, 0);
            ManageArray.array.CopyTo(arrayCopy5, 0);
            ManageArray.array.CopyTo(arrayCopy6, 0);
            ManageArray.array.CopyTo(arrayCopy7, 0);
            ManageArray.array.CopyTo(arrayCopy8, 0);
            ManageArray.array.CopyTo(arrayCopy9, 0);
            ManageArray.array.CopyTo(arrayCopy10, 0);
        }






        //                          Bubble Sort                             //
        public void BubbleSort(int[] array)
        {
            int n = array.Length;
            bool swapped;

            stopwatch.Reset();
            stopwatch.Start();

            do
            {
                swapped = false;
                for (int i = 0; i < n - 1; i++)
                {
                    if (array[i] > array[i + 1])
                    {
                        int temp = array[i];
                        array[i] = array[i + 1];
                        array[i + 1] = temp;
                        swapped = true;
                    }
                }
                n--;
            } while (swapped);

            stopwatch.Stop();
        }
        //                          Shaker Sort                             //
        public void ShakerSort(int[] array)
        {
            int start = 0;
            int end = array.Length - 1;
            bool swapped;

            stopwatch.Reset();
            stopwatch.Start();

            do
            {
                swapped = false;

                for (int i = start; i < end; i++)
                {
                    if (array[i] > array[i + 1])
                    {
                        int temp = array[i];
                        array[i] = array[i + 1];
                        array[i + 1] = temp;
                        swapped = true;
                    }
                }
                end--;

                for (int i = end; i > start; i--)
                {
                    if (array[i] < array[i - 1])
                    {
                        int temp = array[i];
                        array[i] = array[i - 1];
                        array[i - 1] = temp;
                        swapped = true;
                    }
                }
                start++;
            } while (swapped);

            stopwatch.Stop();
        }
        //                          Gnome Sort                              //
        public void GnomeSort(int[] arr)
        {
            int index = 0;

            stopwatch.Reset();
            stopwatch.Start();

            while (index < arr.Length)
            {
                if (index == 0)
                    index++;
                if (arr[index] >= arr[index - 1])
                    index++;
                else
                {
                    int temp = arr[index];
                    arr[index] = arr[index - 1];
                    arr[index - 1] = temp;
                    index--;
                }
            }

            stopwatch.Stop();
        }
        //                          Insertion Sort                          //
        public void InsertionSort(int[] array)
        {
            stopwatch.Reset();
            stopwatch.Start();

            for (int i = 1; i < array.Length; i++)
            {
                int key = array[i];
                int j = i - 1;

                while (j >= 0 && array[j] > key)
                {
                    array[j + 1] = array[j];
                    j = j - 1;
                }

                array[j + 1] = key;
            }

            stopwatch.Stop();
        }
        //                          Selection Sort                          //
        public void SelectionSort(int[] array)
        {
            stopwatch.Reset();
            stopwatch.Start();

            for (int i = 0; i < array.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[j] < array[minIndex])
                    {
                        minIndex = j;
                    }
                }
                int temp = array[minIndex];
                array[minIndex] = array[i];
                array[i] = temp;
            }

            stopwatch.Stop();
        }
        //                          Couting Sort                            //
        public void CountingSort(int[] array)
        {
            int n = array.Length;
            int maxValue = array.Max();
            int[] output = new int[n];
            int[] count = new int[maxValue + 1];
            for (int i = 0; i <= maxValue; ++i)
                count[i] = 0;
            for (int i = 0; i < n; ++i)
                ++count[array[i]];
            for (int i = 1; i <= maxValue; ++i)
                count[i] += count[i - 1];
            for (int i = n - 1; i >= 0; i--)
            {
                output[count[array[i]] - 1] = array[i];
                --count[array[i]];
            }
            for (int i = 0; i < n; ++i)
                array[i] = output[i];
        }




        //                          Merge Sort                              //
        public void MergeSort(int[] array)
        {
            if (startedMergeSort == 0)
            {
                stopwatch.Reset();
                stopwatch.Start();
            }

            startedMergeSort++;

            if (array.Length <= 1)
                return;
            int mid = array.Length / 2;
            int[] left = new int[mid];
            int[] right = new int[array.Length - mid];
            for (int i = 0; i < mid; i++)
                left[i] = array[i];
            for (int i = mid; i < array.Length; i++)
                right[i - mid] = array[i];
            MergeSort(left);
            MergeSort(right);
            Merge(left, right, array);

            durchlauf++;

            if (durchlauf == array.Length)
            {
                stopwatch.Stop();
            }
        }
        private void Merge(int[] left, int[] right, int[] array)
        {
            int i = 0;
            int j = 0;
            int k = 0;
            while (i < left.Length && j < right.Length)
            {
                if (left[i] <= right[j])
                {
                    array[k] = left[i];
                    i++;
                }
                else
                {
                    array[k] = right[j];
                    j++;
                }
                k++;
            }
            while (i < left.Length)
            {
                array[k] = left[i];
                i++;
                k++;
            }
            while (j < right.Length)
            {
                array[k] = right[j];
                j++;
                k++;
            }
        }

        //                          Quick Sort                              //
        public void QuickSort(int[] array, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(array, low, high);
                QuickSort(array, low, pi - 1);
                QuickSort(array, pi + 1, high);
            }
        }
        private int Partition(int[] array, int low, int high)
        {
            int pivot = array[high];
            int i = (low - 1);
            for (int j = low; j < high; j++)
            {
                if (array[j] < pivot)
                {
                    i++;
                    int temp = array[i];
                    array[i] = array[j];
                    array[j] = temp;
                }
            }
            int temp1 = array[i + 1];
            array[i + 1] = array[high];
            array[high] = temp1;
            return i + 1;
        }

        //                          Radix Sort                              //
        public void RadixSort(int[] array)
        {
            stopwatch.Reset();
            stopwatch.Start();

            int n = array.Length;
            int max = GetMax(array, n);
            for (int exp = 1; max / exp > 0; exp *= 10)
                CountSort(array, n, exp);

            stopwatch.Stop();
        }
        private int GetMax(int[] array, int n)
        {
            int max = array[0];
            for (int i = 1; i < n; i++)
                if (array[i] > max)
                    max = array[i];
            return max;
        }
        private void CountSort(int[] array, int n, int exp)
        {
            int[] output = new int[n];
            int i;
            int[] count = new int[10];
            for (i = 0; i < 10; i++)
                count[i] = 0;
            for (i = 0; i < n; i++)
                count[(array[i] / exp) % 10]++;
            for (i = 1; i < 10; i++)
                count[i] += count[i - 1];
            for (i = n - 1; i >= 0; i--)
            {
                output[count[(array[i] / exp) % 10] - 1] = array[i];
                count[(array[i] / exp) % 10]--;
            }
            for (i = 0; i < n; i++)
                array[i] = output[i];
        }

        //                          Heap Sort                               //
        public void HeapSort(int[] array)
        {
            stopwatch.Reset();
            stopwatch.Start();

            int n = array.Length;
            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(array, n, i);
            for (int i = n - 1; i >= 0; i--)
            {
                int temp = array[0];
                array[0] = array[i];
                array[i] = temp;
                Heapify(array, i, 0);
            }

            stopwatch.Stop();
        }
        private void Heapify(int[] array, int n, int i)
        {
            int largest = i;
            int l = 2 * i + 1;
            int r = 2 * i + 2;
            if (l < n && array[l] > array[largest])
                largest = l;
            if (r < n && array[r] > array[largest])
                largest = r;
            if (largest != i)
            {
                int swap = array[i];
                array[i] = array[largest];
                array[largest] = swap;
                Heapify(array, n, largest);
            }
        }





        // ---------------------------------------------------------------- //





        public void TimeOut(string algo)
        {
            TimeSpan ts = stopwatch.Elapsed;
            string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);
            Console.WriteLine($"Dauer {algo} " + elapsedTime);
        }





        int displacement = 0;
        int posVar = 15;



        public void TimeOutAdvanced()
        {
            ElapsedTimeMin = Convert.ToInt32(stopwatch.ElapsedMilliseconds) / 60000;
            ElapsedTimeSec = Convert.ToInt32(stopwatch.ElapsedMilliseconds) / 1000;
            ElapsedTimeMilliSec = Convert.ToInt32(stopwatch.ElapsedMilliseconds) / 100;
            string algo = string.Empty;
            int einheit = "ms".Length;






            for (int i = 0; i < 3; i++)
            {
                durchlaufTimeDeco++;

                if (durchlaufTimeDeco == 1) { displacement = 0; }
                else if (durchlaufTimeDeco == 2) { displacement += 6; }

                if (durchlaufTimeDeco > 1)
                {
                    int padding = displacement;
                    Console.Write(" " + new string(' ', padding) + "╔═══════════════════════╗");
                }
                else
                {
                    int padding = 14;
                    Console.Write(" " + new string(' ', padding) + "╔═══════════════════════╗");
                }
            }

            for (int i = 0; i < 3; i++)
            {
                durchlaufTime++;

                if (durchlaufTime == 1) { displacement = 0; algo = "BubbleSort"; }
                else if (durchlaufTime == 2) { displacement += 6; algo = "ShakerSort"; }
                else if (durchlaufTime == 3) { algo = "GnomeSort"; }

                if (durchlaufTime > 1)
                {
                    int PaddingDauer = displacement;
                    int totalLength = 23;
                    int algoLength = algo.Length;
                    int padding = (totalLength - algoLength) / 2;
                    string paddedAlgo = new string(' ', padding) + algo + new string(' ', totalLength - algoLength - padding);
                    Console.Write(" " + new string(' ', PaddingDauer) + $"║{paddedAlgo}║");
                }
                else
                {
                    int PaddingDauer = posVar;
                    int totalLength = 23;
                    int algoLength = algo.Length;
                    int padding = (totalLength - algoLength) / 2;
                    string paddedAlgo = new string(' ', padding) + algo + new string(' ', totalLength - algoLength - padding);
                    Console.Write("\n" + new string(' ', PaddingDauer) + $"║       {algo}      ║");
                }
            }

            Console.Write("\n");

            durchlaufTime = 0;

            for (int i = 0; i < 3; i++)
            {
                durchlaufTime++;

                if (durchlaufTime == 1) { displacement = 0; algo = "BubbleSort"; }
                else if (durchlaufTime == 2) { displacement += 6; algo = "ShakerSort"; }
                else if (durchlaufTime == 3) { algo = "GnomeSort"; }

                if (durchlaufTime > 1)
                {
                    int padding = displacement;
                    int totalLength = 23;
                    Console.Write(" " + new string(' ', padding) + "╟" + new string('─', totalLength) + "╢");
                }
                else
                {
                    int padding = 14;
                    int totalLength = 23;
                    Console.Write(" " + new string(' ', padding) + "╟" + new string('─', totalLength) + "╢");
                }
            }

            Console.Write("\n");

            durchlaufTime = 0;
            for (int i = 0; i < 3; i++)
            {
                durchlaufTime++;

                if (durchlaufTime == 1) { displacement = 0; }
                else if (durchlaufTime == 2) { displacement += 7; }

                if (durchlaufTime == 3)
                {
                    GnomeSort(arrayCopy3);
                    int PaddingDauer = displacement;
                    int totalLength = 23;
                    string algoTime = stopwatch.ElapsedMilliseconds.ToString();
                    int algoTimeLength = algoTime.Length;
                    int padding = (totalLength - algoTimeLength - einheit) / 2;
                    string paddedAlgoTime = new string(' ', padding) + algoTime + "ms" + new string(' ', totalLength - algoTimeLength - padding - einheit);
                    Console.Write("" + new string(' ', PaddingDauer) + $"║{paddedAlgoTime}║");
                }
                else if (durchlaufTime == 2)
                {
                    ShakerSort(arrayCopy2);
                    int PaddingDauer = displacement;
                    int totalLength = 23;
                    string algoTime = stopwatch.ElapsedMilliseconds.ToString();
                    int algoTimeLength = algoTime.Length;
                    int padding = (totalLength - algoTimeLength - einheit) / 2;
                    string paddedAlgoTime = new string(' ', padding) + algoTime + "ms" + new string(' ', totalLength - algoTimeLength - padding - einheit);
                    Console.Write("" + new string(' ', PaddingDauer) + $"║{paddedAlgoTime}║");
                }
                else
                {
                    BubbleSort(arrayCopy1);
                    int PaddingDauer = posVar;
                    int totalLength = 23;
                    string algoTime = stopwatch.ElapsedMilliseconds.ToString();
                    int algoTimeLength = algoTime.Length;
                    int padding = (totalLength - algoTimeLength - einheit) / 2;
                    string paddedAlgoTime = new string(' ', padding) + algoTime + "ms" + new string(' ', totalLength - algoTimeLength - padding - einheit);
                    Console.Write("" + new string(' ', PaddingDauer) + $"║{paddedAlgoTime}║");
                }
            }


            Console.Write("\n");

            durchlaufTime = 0;
            for (int i = 0; i < 3; i++)
            {
                durchlaufTime++;

                if (durchlaufTime == 1) { displacement = 0; algo = "BubbleSort"; }
                else if (durchlaufTime == 2) { displacement += 6; algo = "ShakerSort"; }
                else if (durchlaufTime == 3) { algo = "GnomeSort"; }

                if (durchlaufTime > 1)
                {
                    int padding = displacement;
                    int totalLength = 23;
                    Console.Write(" " + new string(' ', padding) + "╚" + new string('═', totalLength) + "╝");
                }
                else
                {
                    int padding = 14;
                    int totalLength = 23;
                    Console.Write(" " + new string(' ', padding) + "╚" + new string('═', totalLength) + "╝");
                }
            }


















            Console.Write("\n\n\n");
            durchlaufTimeDeco = 0;
            for (int i = 0; i < 3; i++)
            {
                durchlaufTimeDeco++;

                if (durchlaufTimeDeco == 1) { displacement = 0; }
                else if (durchlaufTimeDeco == 2) { displacement += 6; }

                if (durchlaufTimeDeco > 1)
                {
                    int padding = displacement;
                    Console.Write(" " + new string(' ', padding) + "╔═══════════════════════╗");
                }
                else
                {
                    int padding = 14;
                    Console.Write(" " + new string(' ', padding) + "╔═══════════════════════╗");
                }
            }

            durchlaufTime = 0;
            for (int i = 0; i < 3; i++)
            {
                durchlaufTime++;

                if (durchlaufTime == 1) { displacement = 0; algo = "InsertionSort"; }
                else if (durchlaufTime == 2) { displacement += 6; algo = "SelectionSort"; }
                else if (durchlaufTime == 3) { algo = "CountingSort"; }

                if (durchlaufTime > 1)
                {
                    int PaddingDauer = displacement;
                    int totalLength = 23;
                    int algoLength = algo.Length;
                    int padding = (totalLength - algoLength) / 2;
                    string paddedAlgo = new string(' ', padding) + algo + new string(' ', totalLength - algoLength - padding);
                    Console.Write(" " + new string(' ', PaddingDauer) + $"║{paddedAlgo}║");
                }
                else
                {
                    int PaddingDauer = posVar;
                    int totalLength = 23;
                    int algoLength = algo.Length;
                    int padding = (totalLength - algoLength) / 2;
                    string paddedAlgo = new string(' ', padding) + algo + new string(' ', totalLength - algoLength - padding);
                    Console.Write("\n" + new string(' ', PaddingDauer) + $"║{paddedAlgo}║");
                }
            }

            Console.Write("\n");

            durchlaufTime = 0;

            for (int i = 0; i < 3; i++)
            {
                durchlaufTime++;

                if (durchlaufTime == 1) { displacement = 0; algo = "InsertionSort"; }
                else if (durchlaufTime == 2) { displacement += 6; algo = "SelectionSort"; }
                else if (durchlaufTime == 3) { algo = "CountingSort"; }

                if (durchlaufTime > 1)
                {
                    int padding = displacement;
                    int totalLength = 23;
                    Console.Write(" " + new string(' ', padding) + "╟" + new string('─', totalLength) + "╢");
                }
                else
                {
                    int padding = 14;
                    int totalLength = 23;
                    Console.Write(" " + new string(' ', padding) + "╟" + new string('─', totalLength) + "╢");
                }
            }

            Console.Write("\n");

            durchlaufTime = 0;
            for (int i = 0; i < 3; i++)
            {
                durchlaufTime++;

                if (durchlaufTime == 1) { displacement = 0; }
                else if (durchlaufTime == 2) { displacement += 7; }

                if (durchlaufTime == 3)
                {
                    CountingSort(arrayCopy6);
                    int PaddingDauer = displacement;
                    int totalLength = 23;
                    string algoTime = stopwatch.ElapsedMilliseconds.ToString();
                    int algoTimeLength = algoTime.Length;
                    int padding = (totalLength - algoTimeLength - einheit) / 2;
                    string paddedAlgoTime = new string(' ', padding) + algoTime + "ms" + new string(' ', totalLength - algoTimeLength - padding - einheit);
                    Console.Write("" + new string(' ', PaddingDauer) + $"║{paddedAlgoTime}║");
                }
                else if (durchlaufTime == 2)
                {
                    SelectionSort(arrayCopy5);
                    int PaddingDauer = displacement;
                    int totalLength = 23;
                    string algoTime = stopwatch.ElapsedMilliseconds.ToString();
                    int algoTimeLength = algoTime.Length;
                    int padding = (totalLength - algoTimeLength - einheit) / 2;
                    string paddedAlgoTime = new string(' ', padding) + algoTime + "ms" + new string(' ', totalLength - algoTimeLength - padding - einheit);
                    Console.Write("" + new string(' ', PaddingDauer) + $"║{paddedAlgoTime}║");
                }
                else
                {
                    InsertionSort(arrayCopy4);
                    int PaddingDauer = posVar;
                    int totalLength = 23;
                    string algoTime = stopwatch.ElapsedMilliseconds.ToString();
                    int algoTimeLength = algoTime.Length;
                    int padding = (totalLength - algoTimeLength - einheit) / 2;
                    string paddedAlgoTime = new string(' ', padding) + algoTime + "ms" + new string(' ', totalLength - algoTimeLength - padding - einheit);
                    Console.Write("" + new string(' ', PaddingDauer) + $"║{paddedAlgoTime}║");
                }
            }


            Console.Write("\n");

            durchlaufTime = 0;
            for (int i = 0; i < 3; i++)
            {
                durchlaufTime++;

                if (durchlaufTime == 1) { displacement = 0; algo = "InsertionSort"; }
                else if (durchlaufTime == 2) { displacement += 6; algo = "SelectionSort"; }
                else if (durchlaufTime == 3) { algo = "CountingSort"; }

                if (durchlaufTime > 1)
                {
                    int padding = displacement;
                    int totalLength = 23;
                    Console.Write(" " + new string(' ', padding) + "╚" + new string('═', totalLength) + "╝");
                }
                else
                {
                    int padding = 14;
                    int totalLength = 23;
                    Console.Write(" " + new string(' ', padding) + "╚" + new string('═', totalLength) + "╝");
                }
            }










            Console.Write("\n\n\n");
            durchlaufTimeDeco = 0;
            for (int i = 0; i < 3; i++)
            {
                durchlaufTimeDeco++;

                if (durchlaufTimeDeco == 1) { displacement = 0; }
                else if (durchlaufTimeDeco == 2) { displacement += 6; }

                if (durchlaufTimeDeco > 1)
                {
                    int padding = displacement;
                    Console.Write(" " + new string(' ', padding) + "╔═══════════════════════╗");
                }
                else
                {
                    int padding = 14;
                    Console.Write(" " + new string(' ', padding) + "╔═══════════════════════╗");
                }
            }

            durchlaufTime = 0;
            for (int i = 0; i < 3; i++)
            {
                durchlaufTime++;

                if (durchlaufTime == 1) { displacement = 0; algo = "MergeSort"; }
                else if (durchlaufTime == 2) { displacement += 6; algo = "RadixSort"; }
                else if (durchlaufTime == 3) { algo = "HeapSort"; }

                if (durchlaufTime > 1)
                {
                    int PaddingDauer = displacement;
                    int totalLength = 23;
                    int algoLength = algo.Length;
                    int padding = (totalLength - algoLength) / 2;
                    string paddedAlgo = new string(' ', padding) + algo + new string(' ', totalLength - algoLength - padding);
                    Console.Write(" " + new string(' ', PaddingDauer) + $"║{paddedAlgo}║");
                }
                else
                {
                    int PaddingDauer = posVar;
                    int totalLength = 23;
                    int algoLength = algo.Length;
                    int padding = (totalLength - algoLength) / 2;
                    string paddedAlgo = new string(' ', padding) + algo + new string(' ', totalLength - algoLength - padding);
                    Console.Write("\n" + new string(' ', PaddingDauer) + $"║{paddedAlgo}║");
                }
            }

            Console.Write("\n");

            durchlaufTime = 0;

            for (int i = 0; i < 3; i++)
            {
                durchlaufTime++;

                if (durchlaufTime == 1) { displacement = 0; algo = "MergeSort"; }
                else if (durchlaufTime == 2) { displacement += 6; algo = "RadixSort"; }
                else if (durchlaufTime == 3) { algo = "HeapSort"; }

                if (durchlaufTime > 1)
                {
                    int padding = displacement;
                    int totalLength = 23;
                    Console.Write(" " + new string(' ', padding) + "╟" + new string('─', totalLength) + "╢");
                }
                else
                {
                    int padding = 14;
                    int totalLength = 23;
                    Console.Write(" " + new string(' ', padding) + "╟" + new string('─', totalLength) + "╢");
                }
            }

            Console.Write("\n");

            durchlaufTime = 0;
            for (int i = 0; i < 3; i++)
            {
                durchlaufTime++;

                if (durchlaufTime == 1) { displacement = 0; }
                else if (durchlaufTime == 2) { displacement += 7; }

                if (durchlaufTime == 3)
                {
                    HeapSort(arrayCopy9);
                    int PaddingDauer = displacement;
                    int totalLength = 23;
                    string algoTime = stopwatch.ElapsedMilliseconds.ToString();
                    int algoTimeLength = algoTime.Length;
                    int padding = (totalLength - algoTimeLength - einheit) / 2;
                    string paddedAlgoTime = new string(' ', padding) + algoTime + "ms" + new string(' ', totalLength - algoTimeLength - padding - einheit);
                    Console.Write("" + new string(' ', PaddingDauer) + $"║{paddedAlgoTime}║");
                }
                else if (durchlaufTime == 2)
                {
                    RadixSort(arrayCopy8);
                    int PaddingDauer = displacement;
                    int totalLength = 23;
                    string algoTime = stopwatch.ElapsedMilliseconds.ToString();
                    int algoTimeLength = algoTime.Length;
                    int padding = (totalLength - algoTimeLength - einheit) / 2;
                    string paddedAlgoTime = new string(' ', padding) + algoTime + "ms" + new string(' ', totalLength - algoTimeLength - padding - einheit);
                    Console.Write("" + new string(' ', PaddingDauer) + $"║{paddedAlgoTime}║");
                }
                else
                {
                    MergeSort(arrayCopy7);
                    int PaddingDauer = posVar;
                    int totalLength = 23;
                    string algoTime = stopwatch.ElapsedMilliseconds.ToString();
                    int algoTimeLength = algoTime.Length;
                    int padding = (totalLength - algoTimeLength - einheit) / 2;
                    string paddedAlgoTime = new string(' ', padding) + algoTime + "ms" + new string(' ', totalLength - algoTimeLength - padding - einheit);
                    Console.Write("" + new string(' ', PaddingDauer) + $"║{paddedAlgoTime}║");
                }
            }


            Console.Write("\n");

            durchlaufTime = 0;
            for (int i = 0; i < 3; i++)
            {
                durchlaufTime++;

                if (durchlaufTime == 1) { displacement = 0; algo = "MergeSort"; }
                else if (durchlaufTime == 2) { displacement += 6; algo = "RadixSort"; }
                else if (durchlaufTime == 3) { algo = "HeapSort"; }

                if (durchlaufTime > 1)
                {
                    int padding = displacement;
                    int totalLength = 23;
                    Console.Write(" " + new string(' ', padding) + "╚" + new string('═', totalLength) + "╝");
                }
                else
                {
                    int padding = 14;
                    int totalLength = 23;
                    Console.Write(" " + new string(' ', padding) + "╚" + new string('═', totalLength) + "╝");
                }
            }






            Console.Write("\n\n\n\n\n\n\n\n");
        }
    }
}
