namespace Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int studentGrade1 = 56; 
            //int studentGrade2 = 50; 
            //int studentGrade3 = 40; 
            //int studentGrade4 = 100; 
            //int studentGrade5 = 90;

            //int[] studentGrades = [50,20,1,10,7];

            string[] names = ["bahaa", "mohamed", "nasr", "Mona"];
            //Console.WriteLine(names[0]);
            //names[0] = "Ismaiel";

            //Console.WriteLine(names[0]);


            //Console.WriteLine(studentGrades[3]);

            //int x = 5;
            //x = 90; 

            //Console.WriteLine(names);
            //names = ["bahaa", "mohamed", "asdas"]; 



            // address  = baseAddress  + (index * TypeSize) ;
            // 


            int[] studentGrades = [50, 20, 1, 10, 7];


            int[] arr = new int[5];

            Console.WriteLine( $"before : {arr[3]}");
            Console.WriteLine("enter a number  : ");
            arr[3] = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine( $"After : {arr[3]}");

        }
    }
}
