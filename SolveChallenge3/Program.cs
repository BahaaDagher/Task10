namespace SolveChallenge3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] arr = [1, 2, 3];
            //Console.WriteLine("Before ");
            //Console.WriteLine(arr[0]);
            //Console.WriteLine(arr[1]);
            //Console.WriteLine(arr[2]);

            //arr[0] = 10;

            //Console.WriteLine("After ");
            //Console.WriteLine(arr[0]);
            //Console.WriteLine(arr[1]);
            //Console.WriteLine(arr[2]);



            //int[] arr = new int[3];
            Console.WriteLine("enter the numbers of array");
            arr[0] = Convert.ToInt32(Console.ReadLine()); 
            arr[1] = Convert.ToInt32(Console.ReadLine()); 
            arr[2] = Convert.ToInt32(Console.ReadLine()); 
            Console.WriteLine("Before ");
            Console.WriteLine(arr[0]);
            Console.WriteLine(arr[1]);
            Console.WriteLine(arr[2]);

            arr[0] = 10;

            Console.WriteLine("After ");
            Console.WriteLine(arr[0]);
            Console.WriteLine(arr[1]);
            Console.WriteLine(arr[2]);


            string name = "anas"; 
            Console.WriteLine($"hello {name}");

        }
    }
}
