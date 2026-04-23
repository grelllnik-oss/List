using System;
using System.Collections.Generic;
using System.IO;


namespace List
{

    public class FileMetods
    {
        public static void MyFaile()
        {
            Console.WriteLine($"\t Укажите действие , цифрой!");
            Console.WriteLine($"1.Добавить файл.\n2.Просмотр Файла. \n3.Удаление файла. \n4.Выход");

            while (true)
            {
                if (byte.TryParse(Console.ReadLine(), out byte selection_menu))
                {
                    switch (selection_menu)
                    {
                        case 1:
                            addingFile();
                            break;
                        case 2:
                            viewingFile();
                            break;
                        case 3:
                            removeingFile();
                            break;
                        case 4:
                            Console.WriteLine("Всего хорошего!");
                            return;
                        default:
                            Console.WriteLine("Введите цифру от 1-4");
                            break;

                    }
                }
                else
                {
                    Console.WriteLine("Введите цифру от 1-4");
                }
            }



        }
        public static void addingFile()
        {
            Console.WriteLine("Введите название файла:");
            string nameFile = Console.ReadLine();

            Console.WriteLine("Введите текст в файл:");
            string textFile = Console.ReadLine();

            try
            {
                File.WriteAllText(nameFile, textFile);
                Console.WriteLine("Файл создан!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }


        }
        public static void removeingFile()
        {
            Console.WriteLine("Укажите имя файла для удаления");
            string removeFile = Console.ReadLine();

            try
            {
                File.Delete(removeFile);
                Console.WriteLine("Файл бы удалён");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка:{ex.Message}");
            }

        }
        public static void viewingFile()
        {
            Console.WriteLine("Выберите файл для чтения:");
            string viewingFile = Console.ReadLine();

            try
            {
                string content = File.ReadAllText(viewingFile);
                Console.WriteLine(content);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка:{ex.Message}");
            }
        }
    }
}
