namespace _5_zadachi_za_reshavane
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 4, 5 };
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
            Console.WriteLine(string.Join(" ",arr));
        }
    }
}
