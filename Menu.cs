using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Lab_12
{
    public class Menu
    {
        public static int n;
        public static Transport transports1;
        public static TreeNode idT =null;
        public static TreeNode SearchTree;
        public static int inputTransport = 0;
        public static int inputFunc = 0;
        public static Collection<TreeNode> col;
        public static void MainMenu()
        {

            bool isQuit = false;
            do
            {

                Console.Write("1. Создать идеально сбалансированное дерево\n2. ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Н");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write("а");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("з");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("а");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("д\n");
                Console.ForegroundColor = ConsoleColor.White;


                int input = ProcessInput.ProcessIntInput(1, 2);
                switch (input)
                {
                    case 1:
                        {
                            Console.Write("Введите количество создаваемых объектов: ");
                             n = ProcessInput.ProcessIntInput(1, 100);
                            
                            TreeNode idT = null;
                            idT = Collection<Transport>.IdealTree(n, idT);

                            
                            OperationIdTree();



                            break;
                        }
                    case 2:
                        isQuit = true;
                        break;

                }
            } while (!isQuit);
        }
        public static void OperationIdTree()
        {
            
            bool isQuit = false;
            do
            {
                idT = Collection<Transport>.IdealTree(n, idT);
                Console.Write("1. Вывести дерево\n2.Получить высоту дерева\n3. Преобразовать в дерево поиска\n4. Назад\n");
               


                int input = ProcessInput.ProcessIntInput(1, 4);
                switch (input)
                {
                    case 1:
                        {

                            Collection<Transport>.ShowTree(idT, 5);
                            break;
                        }
                    case 2:
                        {
                            Console.WriteLine($"Высота дерева: {Collection<Transport>.FindTreeHeigth(idT)}");
                            break;
                        }
                    case 3:
                        {
                            
                            OperationSearchTree();
                            break;
                        }

                    case 4:
                        isQuit = true;
                        break;

                }
            } while (!isQuit);
        }
        public static void OperationSearchTree()
        {
            col = new Collection<TreeNode>();
            col.transports = Collection<Transport>.ConvertToSearchTree(idT);
            bool isQuit = false;
            do
            {

                Console.Write("1. Вывести дерево\n2.Добавить элемент\n3. Удалить элемент\n4. Поиск по значению веса\n5. Копирование\n6.Назад\n");



                int input = ProcessInput.ProcessIntInput(1, 6);
                switch (input)
                {
                    case 1:
                        {
                           
                            Collection<Transport>.ShowTree(col.transports, 10);
                            break;
                        }
                    case 2:
                        {
                            col.AddRange();
                            break;
                        }
                    case 3:
                        {
                            col.RemoveRange();
                            

                            break;
                        }
                    case 4:
                        {
                            Console.WriteLine("Введите значение веса");
                            int weight = ProcessIntInput(0, (int)Math.Pow(10, 8));
                            if (col.FindTreeNode(weight) != null)
                            {
                                Console.WriteLine("Найден");
                                Console.WriteLine($"{col.FindTreeNode(weight)}");
                            }
                            else { Console.WriteLine("Не найден"); }
                                break;
                            
                        }
                    case 5:
                        {

                            Collection<TreeNode> deep = col.DeepCopy();
                            Collection<TreeNode> shalow = (Collection<TreeNode>)col.ShallowCopy();
                            Console.WriteLine("Имя оригиналa до изменений");
                            Console.WriteLine($"{col.transports.data.ToString()}");
                            Console.WriteLine("Изменяем оригинал на 'AAA'");
                            col.transports.data.Name = "AAA";
                            Console.WriteLine("Оригинал");
                            Console.WriteLine($"{col.transports.data.ToString()}");
                            Console.WriteLine("Глубокое копирование");
                            Console.WriteLine($"{deep.transports.data.ToString()}");
                            Console.WriteLine("Поверхностное копирование");
                            Console.WriteLine($"{shalow.transports.data.ToString()}");
                            break;
                        }
                    case 6:
                        isQuit = true;
                        break;

                }
            } while (!isQuit);
        }
        
        public static Transport CreateObjectRandom()
        {

            Random random = new Random();
            transports1 = new Transport();
            int temp = random.Next(2);
            
            switch (temp)
            {
                case 0:
                    transports1 = new Car();
                    break;
                case 1:
                    transports1 = new Train();
                    break;
                case 2:
                    transports1 = new Express();
                    break;
            }
            transports1.InitRandom();
            Thread.Sleep(15);
            return transports1;
            //transports1[i].InitRandom();
            

        }
        public static int ProcessIntInput(int min = 1, int max = 2)
        {
            int temp = 0;
            bool check = false;

            while (!check)
            {
                string input = Console.ReadLine();
                if (Int32.TryParse(input, out temp))
                {
                    if (temp >= min && temp <= max)
                        check = true;
                    else
                        Console.WriteLine($"Число должно быть в диапазоне от {min} до {max}");
                }
                else
                {
                    Console.WriteLine($"Введите целое число в диапазоне от {min} до {max}");
                }
            }

            return temp;
        }
    }
}
