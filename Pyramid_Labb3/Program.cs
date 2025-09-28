namespace Pyramid_Labb3
{
   // Erik Ny Sut 25
   // Pryamid Labb 3
   internal class Program
    {

      static int InputNumber()
      {
         // Section where the user inputs height of the Pyramid. 
         // While loop to make sure the user uses numbers

         int inputNumber;
         Console.WriteLine("Fyll i hur hög pyramid du vill bygga:");
         while (!int.TryParse(Console.ReadLine(), out inputNumber))
         {
            Console.WriteLine("Du måste ange heltal");
         }
         Console.Clear(); // Cleaner interface - removes the user input screen and just shows pyramid

         return inputNumber;
      }

      static void Pyramid(int height)
      {
         

         // i = Rownumber
         // j = Spaces
         // k = stars 

         //First loops controlls that that we switch rows for each line

         for (int i = 0; i < height; i++)
         {
            Console.WriteLine();

            // second loop make sure we have enough spaces the center the pyramid,
            // -i removes one space for each row

            for (int j = 0; j < height - i; j++)
            {
               Console.Write(" ");
            }

            // Third loop writes the star, it increase for each row by 2 (2*i +1)
            for (int k = 0; k < 2 * i + 1; k++)
            {
               Console.Write("*");
            }

         }
      }

        static void Main(string[] args)
        {
         int inputNumber = InputNumber();
         Pyramid(inputNumber);
         Console.ReadKey();
      }
   }
}
