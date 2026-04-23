using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;


namespace List
{
    class Program
    {
        static void Main(string[] args)
        {
            
            while (true)
            {
                Console.WriteLine($"\t Укажите действие , цифрой!");
                Console.WriteLine($"1.Хотите создать,удалить,просмотреть файл.\n2.Работа с -Список дел- .\n3.Выход"); 
                if (byte.TryParse(Console.ReadLine(), out byte selection_menu))
                {
                    switch (selection_menu)
                    {
                        case 1:
                            FileMetods.MyFaile();
                            break;
                        case 2:
                            To_Do_List.MyList();
                            break;
                        
                        case 4:
                            Console.WriteLine("Всего хорошего!");
                            return;
                        default:
                            Console.WriteLine("Введите цифру от 1-3");
                            break;

                    }
                }
                else
                {
                    Console.WriteLine("Введите цифру от 1-3");
                }
            }
            
            

        }
        
    }
}
