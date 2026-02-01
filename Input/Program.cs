namespace Input
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // take input from user 
            //userNameOfBahaa = Console.ReadLine(); //  camel Case 
            //UserName = Console.ReadLine(); // Pascal Case 
            //user_name = Console.ReadLine(); // snake case

            //string userName = Console.ReadLine(); // bahaa 

            //Console.WriteLine( "hello : " + userName);
            //Console.WriteLine($"hello : {userName} we are here ");
            // dataType VariableName = value;



            string userName = Console.ReadLine(); // "bahaa" 
            int age = Convert.ToInt32(Console.ReadLine());  // "123" => 123
            double salary = Convert.ToDouble(Console.ReadLine());
            char gender = Convert.ToChar(Console.ReadLine());
            bool isActive = Convert.ToBoolean(Console.ReadLine());



        }
    }
}
