using ConsoleApp5.Entities;

class Program
{
    public static void Main(string[] args)
    {
        Category category = new Category();
        Product product = new Product();
        Order order = new Order();

        while (true) {
            
            Console.WriteLine("1. Add Category");
            Console.WriteLine("2. Add Product");
            Console.WriteLine("3. Add Order");
            Console.WriteLine("4. Delete Category");
            Console.WriteLine("5. Delete Product");
            Console.WriteLine("6. Delete Order");
            Console.WriteLine("7. getbyID Category");
            Console.WriteLine("8. getbyID Product");
            Console.WriteLine("9. getbyID Order");
            Console.WriteLine("10. getAll Categories");
            Console.WriteLine("11. getAll Products");
            Console.WriteLine("12. getAll Orders\n");
            Console.Write("Choose an operation : ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            { 
                case 1:

                    break;
                case 2:
                    
                    break;
                case 3:
                    
                    break;
                case 4:
                    
                    break;
                case 5:
                    
                    break;
                case 6:
                    
                    break;
                case 7:
                    
                    break;
                case 8:
                    
                    break;
                case 9:
                    
                    break;
                case 10:
                    
                    break;
                case 11:
                    
                    break;
                case 12:
                    
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }



        }
    }
}