namespace _4_zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 95, 98, 103, 109, 159 };
            Console.WriteLine(string.Join(" ", arr));
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int maxIndex = i;

                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] > arr[maxIndex])
                    {
                        maxIndex = j;
                    }
                }

                int temp = arr[i];
                arr[i] = arr[maxIndex];
                arr[maxIndex] = temp;

            }
            Console.WriteLine( arr[1]);
            Console.WriteLine(arr[4]);
        }
    }
}
