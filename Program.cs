namespace Session3_MovieTheater
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create array matrix
            int[,] matrix = new int[4, 4];
            //fill matrix with value 1
            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                for (int col = 0; col < matrix.GetLength(1); col++)
                {
                    matrix[row, col] = 1;
                }
            }
            int sum = 16;

            //enter while loop
            while (true)
            {
                Console.WriteLine("please Enter Row Number : ");
                int row = int.Parse(Console.ReadLine());
                //validate row Number
                if (!(row >= 0 && row < matrix.GetLength(0)))
                {
                    Console.WriteLine("Row Number is Out of range");
                    continue;
                }
                Console.WriteLine("Please Enter Col Number : ");
                int col = int.Parse(Console.ReadLine());
                //validate col Number
                if (!(col >= 0 && col < matrix.GetLength(1)))
                {
                    Console.WriteLine("Col. Number is Out of range");
                    continue;
                }
                //check seat availability
                if (matrix[row, col] == 1)
                {
                    matrix[row, col] = 0;
                    Console.WriteLine($"Seat {row} , {col} successfully booked.");
                    sum--;
                }
                //notify User that the seat is Booked.
                else
                {
                    Console.WriteLine("Seat is Booked. Try again");
                    continue;
                }

                //exit if all seats are Booked.
                if (sum == 0)
                {
                    Console.WriteLine("seats are fully booked");
                    break;
                }
            }
        }
    }
}
