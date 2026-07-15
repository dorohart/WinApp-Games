using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Security.Cryptography;

namespace лаба5
{
    /// <summary>
    /// Программа, содержащая в себе 5 пунктов:
    /// 1) Отгадай ответ. 2) Об авторе. 3) Сортировка массивов. 4) Игра САПЁР. 5) Выход из программы.
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            bool isExit = false;
            while (!isExit)
            {
                Console.WriteLine("Меню:\n 1. Отгадай ответ.\n 2. Об авторе.\n 3. Сортировка массивов.\n 4. Игра САПЁР.\n 5. Игра МОРСКОЙ БОЙ.\n 6. Выход из программы.");
                int menu = InputValidate.Inputs();
                switch (menu)
                {
                    case 1:
                        Function.GuessAnswer();
                        break;
                    case 2:
                        Author.AboutAuthor();
                        break;
                    case 3:
                        Console.WriteLine("Используем конструктор без параметров.");
                        SortArr sortArr = new SortArr();
                        SortArr s_1 = new SortArr(); //конструктор без параметров
                        s_1.StartSort();
                        Console.WriteLine("\nИспользуем конструктор с параметрами.");
                        int length = sortArr.InputLengthOfArray();
                        SortArr s_2 = new SortArr(length); //конструктор с параметрами
                        s_2.StartSort();
                        Console.Write("Нажмите любую клавишу для выхода в меню... ");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 4:
                        Game game = new Game();
                        game.StartGame();
                        break;
                    case 5:
                        GameWater gameWater = new GameWater();
                        gameWater.GoGame();
                        break;
                    case 6:
                        Exit exit = new Exit();
                        exit.ExitProgram();
                        break;
                }
            }
        }
    }
    /// <summary>
    ///  Класс, содержащий методы для реализации игры с угадыванием ответа.
    ///  Содержит основной метод с запуском игры, метод с расчетом значения функции и тест.
    /// </summary>
    public static class Function
    {
        /// <summary>
        /// Основной метод класса Function. Осуществляет запрос на ввод числа, считает значение функции от этого числа и
        /// </summary>
        public static void GuessAnswer()
        {
            Console.WriteLine("(Math.Sin(a) + Math.Tan(2 * a)) / Math.Sqrt(Math.Log(Math.Pow(Math.E, 2), 3))");
            Console.WriteLine("Решите данный пример, подставив любое значение а.");
            double a = InputValidate.GetValidDoubleFromConsole("Введите число a: ");
            double result = CalculateFunctionValue(a);
            string formattedResult = result.ToString("F2");
            CheckAnswer(Convert.ToDouble(formattedResult));
        }
        /// <summary>
        /// запускает тест по угадыванию ответа.
        /// </summary>
        public static void CheckAnswer(double formattedResult)
        {
            for (int i = 1; i < 4; i++)
            {
                double trySolve = InputValidate.GetValidDoubleFromConsole($"Попытка №{i}. Введите ваш ответ: ");
                if (trySolve == formattedResult)
                {
                    Console.WriteLine("Правильно, молодец! ");
                    Console.Write("Нажмите любую клавишу для выхода в меню... ");
                    Console.ReadKey();
                    Console.Clear();
                    return;
                }
                else
                {
                    Console.WriteLine($"Неправильно, осталось попыток: {3 - i} ");
                    if (i == 3)
                    {
                        Console.WriteLine($"Вы проиграли! Правильный ответ: {formattedResult} ");
                        Console.Write("Нажмите любую клавишу для выхода в меню... ");
                    }
                }
            }
            Console.ReadKey();
            Console.Clear();
        }
        /// <summary>
        /// возвращает значение функции.
        /// </summary>
        public static double CalculateFunctionValue(double a)
        {
            return (Math.Sin(a) + Math.Tan(2 * a)) / Math.Sqrt(Math.Log(Math.Pow(Math.E, 2), 3));
        }
    }
    /// <summary>
    /// Класс, содержащий метод с информацией об авторе.
    /// </summary>
    public static class Author
    {
        public static void AboutAuthor()
        {
            Console.WriteLine("Автор: Дорохов Артём Андреевич, группа 6104-090301D. ");
            Console.Write("Нажмите любую клавишу для выхода в меню... ");
            Console.ReadKey();
            Console.Clear();
        }
    }
    /// <summary>
    /// Класс, содержащий в себе методы для работы с одномерными массивами.
    /// Имеются методы создания, копирование, вывода и сортировки массивов.
    /// </summary>
    public class SortArr
    {
        private int length_;
        private int[] massiv_;
        /// <summary>
        /// Конструктор без параметров, по умолчанию задает массив длиной 10 элементов.
        /// </summary>
        public SortArr()
        {
            length_ = 10;
            massiv_ = new int[length_];
        }
        /// <summary>
        /// Конструктор с параметрами, передаваемый параметр задается пользователем.
        /// </summary>
        /// <param name="l">Размер массива.</param>
        public SortArr(int l)
        {
            length_ = l;
            massiv_ = new int[length_];
        }
        /// <summary>
        /// Основной метод класса Array, создает массив и его копию, сортирует их шейкерным и пузырьковым методом.
        /// Подсчитывает время сортировки разными способами и разницу между ними, выводит результат.
        /// </summary>
        public void StartSort()
        {
            int[] inarray = InitializeArray(length_, massiv_);
            int[] outarray = CopyArr(inarray);
            Console.WriteLine("Неотсортированный массив: ");
            PrintArr(inarray);
            Console.WriteLine("Отсортированный массив пузырьком: ");
            Stopwatch bubble = new Stopwatch();
            bubble.Start();
            BubbleSort(inarray);
            bubble.Stop();
            PrintArr(inarray);
            Console.WriteLine("Сортировка пузырьком сработала за " + bubble.ElapsedTicks + " тик(а/ов).\n");
            Console.WriteLine("Неотсортированный массив: ");
            PrintArr(outarray);
            Console.WriteLine("Отсортированный массив выбором: ");
            Stopwatch selection = new Stopwatch();
            selection.Start();
            SelectionSort(outarray);
            selection.Stop();
            PrintArr(outarray);
            Console.WriteLine("Сортировка выбором сработала за " + selection.ElapsedTicks + " тик(а/ов).\n");
            if (bubble.ElapsedTicks > selection.ElapsedTicks)
            {
                Console.WriteLine("Сортировка пузырьком быстрее сортировки выбором на " + Math.Abs(selection.ElapsedTicks - bubble.ElapsedTicks) + " тик(а/ов).");
            }
            else
            {
                Console.WriteLine("Сортировка выбором быстрее сортировки пузырьком на " + Math.Abs(bubble.ElapsedTicks - selection.ElapsedTicks) + " тик(а/ов).");
            }
        }
        /// <summary>
        /// Запрос на ввод длины массива с проверкой.
        /// </summary>
        /// <returns>длина массива.</returns>
        public int InputLengthOfArray()
        {
            Console.Write("Введите длину массива: ");
            int length = InputValidate.LengthTryParse();
            return length;
        }
        private int[] InitializeArray(int leng, int[] arr) //инициализация массива
        {
            Random rnd = new Random();
            for (int i = 0; i < leng; i++)
            {
                arr[i] = rnd.Next(-100, 100);
            }
            return arr;
        }
        private int[] CopyArr(int[] inArr) //копирование массива
        {
            int[] outArr = new int[inArr.Length];
            for (int i = 0; i < inArr.Length; i++)
            {
                outArr[i] = inArr[i];
            }
            return outArr;
        }
        private void PrintArr(int[] arr) //вывод массива
        {
            if (arr.Length > 10)
            {
                Console.WriteLine("Длина массива больше 10, вывести его на экран не получится!");
            }
            else
            {
                Console.WriteLine(String.Join("  ", arr));
            }
        }
        private void BubbleSort(int[] arr) //сортировка пузырьком
        {
            for (int i = 1; i < arr.Length; i++)
            {
                for (int j = 0; j < arr.Length - i; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }
        private void SelectionSort(int[] arr) //сортировка выбором
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }
                if (minIndex != i)
                {
                    int temp = arr[i];
                    arr[i] = arr[minIndex];
                    arr[minIndex] = temp;
                }
            }
        }
    }
    /// <summary>
    /// Класс описывает игру Сапёр.
    /// В нём присутствуют приватные поля;
    /// В нем присутствуют методы: 
    /// создание поля(двумерного массива string-ов); 
    /// расстановка мин, вывод поля на экран и подсчитывания количества мин вокруг;
    /// запрашивания ввода координат пользователя, проверка ввода;
    /// проверки на выигрыш или проигрыш;
    /// выход, запрос на ввод с проверкой вводимой строки на соответствие;
    /// логика самой игры.
    /// </summary>
    public class Game
    {
        private int cnt_mines = 5; //количество мин
        private const int size_pole_1 = 5; //размер игрового поля
        private const int size_pole_2 = 5; //размер игрового поля
        private int xod = 0; //количество ходов
        private string[,] pole = new string[size_pole_1, size_pole_2]; //стринговое поле
        private bool[,] pole_bool = new bool[size_pole_1, size_pole_2]; //булевое поле
        private bool gameOver; //флаг
        /// <summary>
        /// Основной метод класса Game.
        /// </summary>
        public void StartGame()
        {
            gameOver = false;
            while (!gameOver)
            {
                InitializeGame();
            }
        }
        /// <summary>
        /// Метод класса Game, осуществляет всю логику игры.
        /// </summary>
        public void InitializeGame()
        {
            Console.Clear();
            Console.WriteLine("Поиграем в сапёра! перед вами поле 5 х 5, в котором находится 5 мин.");
            Console.WriteLine("Ваша задача - открыть все безопасные клетки, не попав на мину.");
            Console.WriteLine("M - мины, Х - неоткрытые клетки.");
            Console.WriteLine("Так же по ходу действий в выбранной вами клетке будет отображаться количество мин вокруг.");
            InitializePole();
            while (!gameOver)
            {
                VivodPole();
                Win();
            }
        }
        public string[,] InitializePole()
        {
            Random rnd = new Random();
            while (cnt_mines > 0)
            {
                int n = rnd.Next(size_pole_1);
                int m = rnd.Next(size_pole_2);
                if (pole[n, m] != "M")
                {
                    pole[n, m] = "M";
                    cnt_mines--;
                }
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (pole[i, j] != "M")
                        {
                            pole[i, j] = "X";
                        }
                    }
                }
            }
            return pole;
        }
        public string[,] VivodPole()
        {
            Console.WriteLine("\n\t[A]\t[B]\t[C]\t[D]\t[E]\n");
            for (int i = 0; i < size_pole_1; i++)
            {
                Console.Write($"{i + 1})\t ");
                for (int j = 0; j < size_pole_2; j++)
                {
                    if (!gameOver)
                    {
                        int cnt_Round = 0;
                        if (pole_bool[i, j])
                        {
                            if (i != 0 && pole[i - 1, j] == "M")
                            {
                                cnt_Round++;
                            }
                            if (j != 0 && pole[i, j - 1] == "M")
                            {
                                cnt_Round++;
                            }
                            if (i != size_pole_1 - 1 && pole[i + 1, j] == "M")
                            {
                                cnt_Round++;
                            }
                            if (j != size_pole_2 - 1 && pole[i, j + 1] == "M")
                            {
                                cnt_Round++;
                            }
                            if (i != 0 && j != 0 && pole[i - 1, j - 1] == "M")
                            {
                                cnt_Round++;
                            }
                            if (i != 0 && j != size_pole_2 - 1 && pole[i - 1, j + 1] == "M")
                            {
                                cnt_Round++;
                            }
                            if (i != size_pole_1 - 1 && j != 0 && pole[i + 1, j - 1] == "M")
                            {
                                cnt_Round++;
                            }
                            if (i != size_pole_1 - 1 && j != size_pole_2 - 1 && pole[i + 1, j + 1] == "M")
                            {
                                cnt_Round++;
                            }
                            pole[i, j] = cnt_Round.ToString();
                            Console.Write(pole[i, j] + " \t ");
                        }
                        else
                        {
                            if (xod == 20)
                            {
                                Console.Write("M\t ");
                            }
                            else
                            {
                                Console.Write("X\t ");
                            }
                        }
                    }
                    else
                    {
                        if (!pole_bool[i, j])
                        {
                            if (pole[i, j] == "M")
                            {
                                Console.Write("M\t ");
                            }
                            else
                            {
                                Console.Write("X\t ");
                            }
                        }
                        else
                        {
                            if (pole[i, j] == "M")
                            {
                                Console.Write("M\t ");
                            }
                            else
                            {
                                int cnt_Round = 0;
                                if (pole_bool[i, j])
                                {
                                    if (i != 0 && pole[i - 1, j] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    if (j != 0 && pole[i, j - 1] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    if (i != size_pole_1 - 1 && pole[i + 1, j] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    if (j != size_pole_2 - 1 && pole[i, j + 1] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    if (i != 0 && j != 0 && pole[i - 1, j - 1] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    if (i != 0 && j != size_pole_2 - 1 && pole[i - 1, j + 1] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    if (i != size_pole_1 - 1 && j != 0 && pole[i + 1, j - 1] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    if (i != size_pole_1 - 1 && j != size_pole_2 - 1 && pole[i + 1, j + 1] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    pole[i, j] = cnt_Round.ToString();
                                    Console.Write(pole[i, j] + " \t ");
                                }
                            }
                        }
                    }
                }
                Console.WriteLine("\n");
            }
            xod++;
            return pole;
        }
        public void InputAnswer()
        {
            string vvod = Console.ReadLine().ToUpper();
            if (vvod.Length == 2 && vvod[0] >= 'A' && vvod[0] <= 'E' && vvod[1] >= '1' && vvod[1] <= '5')
            {
                int n = vvod[0] - 'A';
                int m = vvod[1] - '1';
                if (!pole_bool[m, n])
                {
                    pole_bool[m, n] = true;
                    Lose(n, m);
                }
                else
                {
                    Console.Write("Эта координата уже открыта, попробуйте другую: ");
                    InputAnswer();
                }
            }
            else
            {
                Console.Write("Введите корректное значение координат: ");
                InputAnswer();
            }
        }
        public void Lose(int n, int m)
        {
            if (pole[m, n] == "M")
            {
                gameOver = true;
                Console.Clear();
                Console.WriteLine("Поиграем в сапёра! перед вами поле 5 х 5, в котором находится 5 мин.");
                Console.WriteLine("Ваша задача - открыть все безопасные клетки, не попав на мину.");
                Console.WriteLine("M - мины, Х - неоткрытые клетки.");
                Console.WriteLine("Так же по ходу действий в выбранной вами клетке будет отображаться количество мин вокруг.");
                pole_bool[m, n] = true;
                VivodPole();
                Console.WriteLine("Вы попали на мину! Проигрыш!");
                Console.WriteLine("Игра окончена.");
                Console.Write("Желаете сыграть еще раз? (д/н): ");
                Vixod();
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Поиграем в сапёра! перед вами поле 5 х 5, в котором находится 5 мин.");
                Console.WriteLine("Ваша задача - открыть все безопасные клетки, не попав на мину.");
                Console.WriteLine("M - мины, Х - неоткрытые клетки.");
                Console.WriteLine("Так же по ходу действий в выбранной вами клетке будет отображаться количество мин вокруг.");
            }
        }
        public void Win()
        {
            if (xod == 21)
            {
                gameOver = true;
                Console.WriteLine("Вы обнаружили все мины! Выигрыш!");
                Console.WriteLine("Игра окончена.");
                Console.Write("Желаете сыграть еще раз? (д/н): ");
                Vixod();
            }
            else
            {
                Console.Write("Введите координаты клетки, которую хотите открыть (А1): ");
                InputAnswer();
            }
        }
        public void Vixod()
        {
            string playAgain = Console.ReadLine();
            switch (playAgain)
            {
                case "д":
                    gameOver = false;
                    Array.Clear(pole, 0, size_pole_1 * size_pole_2);
                    Array.Clear(pole_bool, 0, size_pole_1 * size_pole_2);
                    cnt_mines = 5;
                    xod = 0;
                    Console.Clear();
                    InitializeGame();
                    break;
                case "н":
                    Array.Clear(pole, 0, size_pole_1 * size_pole_2);
                    Array.Clear(pole_bool, 0, size_pole_1 * size_pole_2);
                    cnt_mines = 5;
                    xod = 0;
                    gameOver = true;
                    Console.Clear();
                    break;
                default:
                    Console.Write("Введите корректное значение: ");
                    Vixod();
                    break;
            }
        }
    }
    /// <summary>
    /// Класс, содержащий метод выхода из программы.
    /// </summary>
    public class Exit
    {
        public bool ExitProgram()
        {
            Console.Write("Вы действительно хотите выйти из программы? (д/н): ");
            bool exit = false;
            char answer = InputValidate.ExitTryParse();
            switch (answer)
            {
                case 'д':
                    exit = true;
                    Environment.Exit(0);
                    break;
                case 'н':
                    Console.Clear();
                    break;
            }
            return exit;
        }
    }
    /// <summary>
    /// Класс, содержащий в себе запросы ввода с проверкой.
    /// </summary>
    public static class InputValidate
    {
        /// <summary>
        /// Запрос ввода с проверкой на тип int вводимого.
        /// </summary>
        /// <returns>введенное число типа int</returns>
        public static int Inputs()
        {
            string choice = Console.ReadLine();
            bool checker = false;
            int value = 0;
            while (!checker)
            {
                if (int.TryParse(choice, out value) && value >= 1 && value <= 6)
                {
                    checker = true;
                }
                else
                {
                    Console.WriteLine("Введите корректное значение меню от 1 до 6:");
                    choice = Console.ReadLine();
                }
            }
            return value;
        }
        /// <summary>
        /// Запрос ввода с проверкой на тип double вводимого.
        /// </summary>
        /// <param name="message">Строка для указания запрашиваемого вводимого.</param>
        /// <returns>введенное число типа double</returns>
        public static double GetValidDoubleFromConsole(string message)
        {
            double result;
            Console.Write(message);
            while (!double.TryParse(Console.ReadLine(), out result))
            {
                Console.Write("Введите корректное значение числа а: ");
            }
            return result;
        }
        /// <summary>
        /// Запрос ввода с проверкой на тип int вводимого.
        /// </summary>
        /// <returns>введенное число типа int</returns>
        public static int LengthTryParse()
        {
            int result;
            while (!int.TryParse(Console.ReadLine(), out result) || result <= 0)
            {
                Console.Write("Введите корректное значение длины массива: ");
            }
            return result;
        }
        /// <summary>
        /// Запрос ввода с проверкой на тип char вводимого.
        /// </summary>
        /// <returns>введенное число типа char</returns>
        public static char ExitTryParse()
        {
            char result;
            while (!char.TryParse(Console.ReadLine(), out result) || (result != 'д' && result != 'н'))
            {
                Console.Write("Введите корректное значение: ");
            }
            return result;
        }

    }
    /// <summary>
    /// Класс описывает игру Морской Бой.
    /// <summary>
    public class GameWater
    {
        private const int size1 = 8;
        private const int size2 = 8;
        private string[,] pole1 = new string[size1, size2];
        private bool[,] pole_bool1 = new bool[size1, size2];
        private string[,] pole2 = new string[size2, size2];
        private bool[,] pole_bool2 = new bool[size2, size2];
        private int cnt_lincor = 1;
        private int cnt_creser = 2;
        private int cnt_esmins = 3;
        private int cnt_cater = 4;
        private bool gameOver;
        private bool isfirst;
        private int cnt_kletki_korab1 = 0;
        private int cnt_kletki_korab2 = 0;
        private bool isTwoAtaka;
        public void GoGame()
        {
            Console.Clear();
            gameOver = false;
            isfirst = true;
            isTwoAtaka = false;
            Initialize();
            PrintPrivate();
            Console.WriteLine("Поля заблокированы!");
            Console.Write("Нажмите любую клавишу для начала игры: ");
            Console.ReadKey();
            Console.Clear();
            while (!gameOver)
            {
                Print();
                InputGamers();
            }
        }
        public void PrintInformation()
        {
            Console.WriteLine("Поиграем в Морской Бой! Перед вами 2 поля, ваше и вашего соперника.");
            Console.WriteLine("У каждого игрока на поле расположены 1 линкор (4), 2 крейсера (3), 3 эсминца (2) и 4 катера (1).  ");
            Console.WriteLine("Все корабли расставлены в случайном порядке без участия игроков.");
            Console.WriteLine("Игроки поочередно атакуют, и если кто-то попадает по кораблю, он получает право на повторную атаку.");
            Console.WriteLine("ПОДСКАЗКА ПО СИМВОЛАМ: '~' - неоткрытая вами клетка, '#' - атакованная вами пустая клетка, '1/2/3/4' - корабли, \n'*' - ваш корабль атаковали в этом месте.");
            Console.WriteLine("Ваши личные корабли при вашем ходе всегда будут видны вам.");
            Console.WriteLine("Постарайтесь поразить все вражеские корабли быстрее вашего соперника. Удачи!");
        }
        public void Initialize()
        {
            cnt_lincor = 1;
            cnt_creser = 2;
            cnt_esmins = 3;
            cnt_cater = 4;
            Random random = new Random();
            while (cnt_lincor != 0 || cnt_creser != 0 || cnt_esmins != 0 || cnt_cater != 0)
            {
                int n = random.Next(size1);
                int m = random.Next(size2);
                int xy = random.Next(2);
                int vverxVlevo_vnizVpravo = random.Next(2);
                if (cnt_lincor != 0)
                {
                    if (pole1[n, m] != "4")
                    {
                        pole1[n, m] = "4";
                        if (xy == 0)
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (n - 3 >= 0)
                                {
                                    pole1[n - 1, m] = "4";
                                    pole1[n - 2, m] = "4";
                                    pole1[n - 3, m] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole1[n + 1, m] = "4";
                                    pole1[n + 2, m] = "4";
                                    pole1[n + 3, m] = "4";
                                    cnt_lincor--;
                                }
                            }
                            else
                            {
                                if (n + 3 <= 7)
                                {
                                    pole1[n + 1, m] = "4";
                                    pole1[n + 2, m] = "4";
                                    pole1[n + 3, m] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole1[n - 1, m] = "4";
                                    pole1[n - 2, m] = "4";
                                    pole1[n - 3, m] = "4";
                                    cnt_lincor--;
                                }
                            }
                        }
                        else
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (m - 3 >= 0)
                                {
                                    pole1[n, m - 1] = "4";
                                    pole1[n, m - 2] = "4";
                                    pole1[n, m - 3] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole1[n, m + 1] = "4";
                                    pole1[n, m + 2] = "4";
                                    pole1[n, m + 3] = "4";
                                    cnt_lincor--;
                                }
                            }
                            else
                            {
                                if (m + 3 <= 7)
                                {
                                    pole1[n, m + 1] = "4";
                                    pole1[n, m + 2] = "4";
                                    pole1[n, m + 3] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole1[n, m - 1] = "4";
                                    pole1[n, m - 2] = "4";
                                    pole1[n, m - 3] = "4";
                                    cnt_lincor--;
                                }
                            }
                        }
                    }
                }
                else if (cnt_creser != 0)
                {
                    if (pole1[n, m] != "4" && pole1[n, m] != "3")
                    {
                        if (xy == 0)
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (n - 3 >= 0 && pole1[n - 1, m] != "4" && pole1[n - 2, m] != "4" && pole1[n - 1, m] != "3" && pole1[n - 2, m] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n - 1, m] = "3";
                                    pole1[n - 2, m] = "3";
                                    cnt_creser--;
                                }
                                else if (n - 3 < 0 && pole1[n + 1, m] != "4" && pole1[n + 2, m] != "4" && pole1[n + 1, m] != "3" && pole1[n + 2, m] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n + 1, m] = "3";
                                    pole1[n + 2, m] = "3";
                                    cnt_creser--;
                                }
                            }
                            else
                            {
                                if (n + 3 <= 7 && pole1[n + 1, m] != "4" && pole1[n + 2, m] != "4" && pole1[n + 1, m] != "3" && pole1[n + 2, m] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n + 1, m] = "3";
                                    pole1[n + 2, m] = "3";
                                    cnt_creser--;
                                }
                                else if (n + 3 > 7 && pole1[n - 1, m] != "4" && pole1[n - 2, m] != "4" && pole1[n - 1, m] != "3" && pole1[n - 2, m] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n - 1, m] = "3";
                                    pole1[n - 2, m] = "3";
                                    cnt_creser--;
                                }
                            }
                        }
                        else
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (m - 3 >= 0 && pole1[n, m - 1] != "4" && pole1[n, m - 2] != "4" && pole1[n, m - 1] != "3" && pole1[n, m - 2] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n, m - 1] = "3";
                                    pole1[n, m - 2] = "3";
                                    cnt_creser--;
                                }
                                else if (m - 3 < 0 && pole1[n, m + 1] != "4" && pole1[n, m + 2] != "4" && pole1[n, m + 1] != "3" && pole1[n, m + 2] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n, m + 1] = "3";
                                    pole1[n, m + 2] = "3";
                                    cnt_creser--;
                                }
                            }
                            else
                            {
                                if (m + 3 <= 7 && pole1[n, m + 1] != "4" && pole1[n, m + 2] != "4" && pole1[n, m + 1] != "3" && pole1[n, m + 2] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n, m + 1] = "3";
                                    pole1[n, m + 2] = "3";
                                    cnt_creser--;
                                }
                                else if (m + 3 > 7 && pole1[n, m - 1] != "4" && pole1[n, m - 2] != "4" && pole1[n, m - 1] != "3" && pole1[n, m - 2] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n, m - 1] = "3";
                                    pole1[n, m - 2] = "3";
                                    cnt_creser--;
                                }
                            }
                        }
                    }
                }
                else if (cnt_esmins != 0)
                {
                    if (pole1[n, m] != "4" && pole1[n, m] != "3" && pole1[n, m] != "2")
                    {
                        if (xy == 0)
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (n - 3 >= 0 && pole1[n - 1, m] != "4" && pole1[n - 1, m] != "3" && pole1[n - 1, m] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n - 1, m] = "2";
                                    cnt_esmins--;
                                }
                                else if (n - 3 < 0 && pole1[n + 1, m] != "4" && pole1[n + 1, m] != "3" && pole1[n + 1, m] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n + 1, m] = "2";
                                    cnt_esmins--;
                                }
                            }
                            else
                            {
                                if (n + 3 <= 7 && pole1[n + 1, m] != "4" && pole1[n + 1, m] != "3" && pole1[n + 1, m] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n + 1, m] = "2";
                                    cnt_esmins--;
                                }
                                else if (n + 3 > 7 && pole1[n - 1, m] != "4" && pole1[n - 1, m] != "3" && pole1[n - 1, m] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n - 1, m] = "2";
                                    cnt_esmins--;
                                }
                            }
                        }
                        else
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (m - 3 >= 0 && pole1[n, m - 1] != "4" && pole1[n, m - 1] != "3" && pole1[n, m - 1] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n, m - 1] = "2";
                                    cnt_esmins--;
                                }
                                else if (m - 3 < 0 && pole1[n, m + 1] != "4" && pole1[n, m + 1] != "3" && pole1[n, m + 1] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n, m + 1] = "2";
                                    cnt_esmins--;
                                }
                            }
                            else
                            {
                                if (m + 3 <= 7 && pole1[n, m + 1] != "4" && pole1[n, m + 1] != "3" && pole1[n, m + 1] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n, m + 1] = "2";
                                    cnt_esmins--;
                                }
                                else if (m + 3 > 7 && pole1[n, m - 1] != "4" && pole1[n, m - 1] != "3" && pole1[n, m - 1] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n, m - 1] = "2";
                                    cnt_esmins--;
                                }
                            }
                        }
                    }
                }
                else if (cnt_cater != 0)
                {
                    if (pole1[n, m] != "4" && pole1[n, m] != "3" && pole1[n, m] != "2" && pole1[n, m] != "1")
                    {
                        pole1[n, m] = "1";
                        cnt_cater--;
                    }
                }
            }
            for (int i = 0; i < size1; i++)
            {
                for (int j = 0; j < size2; j++)
                {
                    if (pole1[i, j] != "4" && pole1[i, j] != "3" && pole1[i, j] != "2" && pole1[i, j] != "1") pole1[i, j] = "~";
                }
            }
            cnt_lincor = 1;
            cnt_creser = 2;
            cnt_esmins = 3;
            cnt_cater = 4;
            while (cnt_lincor != 0 || cnt_creser != 0 || cnt_esmins != 0 || cnt_cater != 0)
            {
                int n = random.Next(size1);
                int m = random.Next(size2);
                int xy = random.Next(2);
                int vverxVlevo_vnizVpravo = random.Next(2);
                if (cnt_lincor != 0)
                {
                    if (pole2[n, m] != "4")
                    {
                        pole2[n, m] = "4";
                        if (xy == 0)
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (n - 3 >= 0)
                                {
                                    pole2[n - 1, m] = "4";
                                    pole2[n - 2, m] = "4";
                                    pole2[n - 3, m] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole2[n + 1, m] = "4";
                                    pole2[n + 2, m] = "4";
                                    pole2[n + 3, m] = "4";
                                    cnt_lincor--;
                                }
                            }
                            else
                            {
                                if (n + 3 <= 7)
                                {
                                    pole2[n + 1, m] = "4";
                                    pole2[n + 2, m] = "4";
                                    pole2[n + 3, m] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole2[n - 1, m] = "4";
                                    pole2[n - 2, m] = "4";
                                    pole2[n - 3, m] = "4";
                                    cnt_lincor--;
                                }
                            }
                        }
                        else
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (m - 3 >= 0)
                                {
                                    pole2[n, m - 1] = "4";
                                    pole2[n, m - 2] = "4";
                                    pole2[n, m - 3] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole2[n, m + 1] = "4";
                                    pole2[n, m + 2] = "4";
                                    pole2[n, m + 3] = "4";
                                    cnt_lincor--;
                                }
                            }
                            else
                            {
                                if (m + 3 <= 7)
                                {
                                    pole2[n, m + 1] = "4";
                                    pole2[n, m + 2] = "4";
                                    pole2[n, m + 3] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole2[n, m - 1] = "4";
                                    pole2[n, m - 2] = "4";
                                    pole2[n, m - 3] = "4";
                                    cnt_lincor--;
                                }
                            }
                        }
                    }
                }
                else if (cnt_creser != 0)
                {
                    if (pole2[n, m] != "4" && pole2[n, m] != "3")
                    {
                        if (xy == 0)
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (n - 3 >= 0 && pole2[n - 1, m] != "4" && pole2[n - 2, m] != "4" && pole2[n - 1, m] != "3" && pole2[n - 2, m] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n - 1, m] = "3";
                                    pole2[n - 2, m] = "3";
                                    cnt_creser--;
                                }
                                else if (n - 3 < 0 && pole2[n + 1, m] != "4" && pole2[n + 2, m] != "4" && pole2[n + 1, m] != "3" && pole2[n + 2, m] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n + 1, m] = "3";
                                    pole2[n + 2, m] = "3";
                                    cnt_creser--;
                                }
                            }
                            else
                            {
                                if (n + 3 <= 7 && pole2[n + 1, m] != "4" && pole2[n + 2, m] != "4" && pole2[n + 1, m] != "3" && pole2[n + 2, m] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n + 1, m] = "3";
                                    pole2[n + 2, m] = "3";
                                    cnt_creser--;
                                }
                                else if (n + 3 > 7 && pole2[n - 1, m] != "4" && pole2[n - 2, m] != "4" && pole2[n - 1, m] != "3" && pole2[n - 2, m] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n - 1, m] = "3";
                                    pole2[n - 2, m] = "3";
                                    cnt_creser--;
                                }
                            }
                        }
                        else
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (m - 3 >= 0 && pole2[n, m - 1] != "4" && pole2[n, m - 2] != "4" && pole2[n, m - 1] != "3" && pole2[n, m - 2] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n, m - 1] = "3";
                                    pole2[n, m - 2] = "3";
                                    cnt_creser--;
                                }
                                else if (m - 3 < 0 && pole2[n, m + 1] != "4" && pole2[n, m + 2] != "4" && pole2[n, m + 1] != "3" && pole2[n, m + 2] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n, m + 1] = "3";
                                    pole2[n, m + 2] = "3";
                                    cnt_creser--;
                                }
                            }
                            else
                            {
                                if (m + 3 <= 7 && pole2[n, m + 1] != "4" && pole2[n, m + 2] != "4" && pole2[n, m + 1] != "3" && pole2[n, m + 2] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n, m + 1] = "3";
                                    pole2[n, m + 2] = "3";
                                    cnt_creser--;
                                }
                                else if (m + 3 > 7 && pole2[n, m - 1] != "4" && pole2[n, m - 2] != "4" && pole2[n, m - 1] != "3" && pole2[n, m - 2] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n, m - 1] = "3";
                                    pole2[n, m - 2] = "3";
                                    cnt_creser--;
                                }
                            }
                        }
                    }
                }
                else if (cnt_esmins != 0)
                {
                    if (pole2[n, m] != "4" && pole2[n, m] != "3" && pole2[n, m] != "2")
                    {
                        if (xy == 0)
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (n - 3 >= 0 && pole2[n - 1, m] != "4" && pole2[n - 1, m] != "3" && pole2[n - 1, m] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n - 1, m] = "2";
                                    cnt_esmins--;
                                }
                                else if (n - 3 < 0 && pole2[n + 1, m] != "4" && pole2[n + 1, m] != "3" && pole2[n + 1, m] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n + 1, m] = "2";
                                    cnt_esmins--;
                                }
                            }
                            else
                            {
                                if (n + 3 <= 7 && pole2[n + 1, m] != "4" && pole2[n + 1, m] != "3" && pole2[n + 1, m] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n + 1, m] = "2";
                                    cnt_esmins--;
                                }
                                else if (n + 3 > 7 && pole2[n - 1, m] != "4" && pole2[n - 1, m] != "3" && pole2[n - 1, m] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n - 1, m] = "2";
                                    cnt_esmins--;
                                }
                            }
                        }
                        else
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (m - 3 >= 0 && pole2[n, m - 1] != "4" && pole2[n, m - 1] != "3" && pole2[n, m - 1] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n, m - 1] = "2";
                                    cnt_esmins--;
                                }
                                else if (m - 3 < 0 && pole2[n, m + 1] != "4" && pole2[n, m + 1] != "3" && pole2[n, m + 1] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n, m + 1] = "2";
                                    cnt_esmins--;
                                }
                            }
                            else
                            {
                                if (m + 3 <= 7 && pole2[n, m + 1] != "4" && pole2[n, m + 1] != "3" && pole2[n, m + 1] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n, m + 1] = "2";
                                    cnt_esmins--;
                                }
                                else if (m + 3 > 7 && pole2[n, m - 1] != "4" && pole2[n, m - 1] != "3" && pole2[n, m - 1] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n, m - 1] = "2";
                                    cnt_esmins--;
                                }
                            }
                        }
                    }
                }
                else if (cnt_cater != 0)
                {
                    if (pole2[n, m] != "4" && pole2[n, m] != "3" && pole2[n, m] != "2" && pole2[n, m] != "1")
                    {
                        pole2[n, m] = "1";
                        cnt_cater--;
                    }
                }
            }
            for (int i = 0; i < size1; i++)
            {
                for (int j = 0; j < size2; j++)
                {
                    if (pole2[i, j] != "4" && pole2[i, j] != "3" && pole2[i, j] != "2" && pole2[i, j] != "1") pole2[i, j] = "~";
                }
            }
        }
        public void Print()
        {
            PrintInformation();
            Console.WriteLine();
            Console.WriteLine("            Поле игрока №1                                Поле игрока №2");
            Console.WriteLine();
            Console.WriteLine("        a  b  c  d  e  f  g  h                        a  b  c  d  e  f  g  h");
            for (int i = 0; i < size1; i++)
            {
                Console.Write($"  {i}  |");
                if (isfirst == true)
                {
                    for (int j = 0; j < size2; j++)
                    {
                        if (j != 7)
                        {
                            if (pole_bool1[i, j] && (pole1[i, j] == "1" || pole1[i, j] == "2" || pole1[i, j] == "3" || pole1[i, j] == "4"))
                            {
                                Console.Write("  *");
                            }
                            else Console.Write($"  {pole1[i, j]}");
                        }
                        else
                        {
                            if (pole_bool1[i, j] && (pole1[i, j] == "1" || pole1[i, j] == "2" || pole1[i, j] == "3" || pole1[i, j] == "4"))
                            {
                                Console.Write("  *                ");
                            }
                            else Console.Write($"  {pole1[i, j]}                ");
                        }
                    }
                    Console.Write($"  {i}  |");
                    for (int j = 0; j < size2; j++)
                    {
                        if (pole_bool2[i, j])
                        {
                            if (pole2[i, j] == "~")
                            {
                                pole2[i, j] = "#";
                                Console.Write($"  {pole2[i, j]}");
                            }
                            else Console.Write($"  {pole2[i, j]}");
                        }    
                        else Console.Write("  ~");
                    }
                    Console.WriteLine();
                }
                else
                {
                    for (int j = 0; j < size2; j++)
                    {
                        if (pole_bool1[i, j])
                        {
                            if (pole1[i, j] == "~")
                            {
                                pole1[i, j] = "#";
                                if (j != 7) Console.Write($"  {pole1[i, j]}");
                                else Console.Write($"  {pole1[i, j]}                ");
                            }
                            else
                            {
                                if (j != 7) Console.Write($"  {pole1[i, j]}");
                                else Console.Write($"  {pole1[i, j]}                ");
                            }
                        }
                        else
                        {
                            if (j != 7) Console.Write("  ~");
                            else Console.Write("  ~                ");
                        }
                    }
                    Console.Write($"  {i}  |");
                    for (int j = 0; j < size2; j++)
                    {
                        if (pole_bool2[i, j] && (pole2[i, j] == "1" || pole2[i, j] == "2" || pole2[i, j] == "3" || pole2[i, j] == "4"))
                        {
                            Console.Write("  *");
                        }
                        else Console.Write($"  {pole2[i, j]}");
                    }
                    Console.WriteLine();
                }
            }
            Console.WriteLine();
        }
        public void PrintPrivate()
        {
            PrintInformation();
            Console.WriteLine();
            Console.WriteLine("            Поле игрока №1                                Поле игрока №2");
            Console.WriteLine();
            Console.WriteLine("        a  b  c  d  e  f  g  h                        a  b  c  d  e  f  g  h");
            for (int i = 0; i < size1; i++)
            {
                Console.Write($"  {i}  |");
                for (int j = 0; j < size2; j++)
                {
                    if (j != 7) Console.Write("  ~");
                    else Console.Write("  ~                ");
                }
                Console.Write($"  {i}  |");
                for (int j = 0; j < size2; j++)
                {
                    Console.Write("  ~");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
        public void PrintPublic()
        {
            PrintInformation();
            Console.WriteLine();
            Console.WriteLine("              Поле игрока №1                               Поле игрока №2");
            Console.WriteLine();
            Console.WriteLine("        a  b  c  d  e  f  g  h                        a  b  c  d  e  f  g  h");
            for (int i = 0; i < size1; i++)
            {
                Console.Write($"  {i}  |");
                for (int j = 0; j < size2; j++)
                {
                    if (j != 7) Console.Write($"  {pole1[i, j]}");
                    else Console.Write($"  {pole1[i, j]}                ");
                }
                Console.Write($"  {i}  |");
                for (int j = 0; j < size2; j++)
                {
                    Console.Write($"  {pole1[i, j]}");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
        public void InputGamers()
        {
            isTwoAtaka = false;
            if (isfirst == true)
            {
                Console.Write("Ход игрока 1. Введите координату для атаки (a0): ");
                string vvod = Console.ReadLine().ToUpper();
                if (vvod.Length == 2 && vvod[0] >= 'A' && vvod[0] <= 'H' && vvod[1] >= '0' && vvod[1] <= '7')
                {
                    int a = vvod[0] - 'A';
                    int b = vvod[1] - '0';
                    if (!pole_bool2[b, a])
                    {
                        pole_bool2[b, a] = true;
                        if (pole2[b, a] == "1" || pole2[b, a] == "2" || pole2[b, a] == "3" || pole2[b, a] == "4")
                        {
                            cnt_kletki_korab2++;
                            isTwoAtaka = true;
                        }
                        WinOrLose();
                    }
                    else
                    {
                        Console.WriteLine("Эта координата уже атакована, попробуйте другую!");
                        InputGamers();
                    }
                }
                else
                {
                    Console.WriteLine("Некорректный ввод!");
                    InputGamers();
                }
            }
            else
            {
                Console.Write("Ход игрока 2. Введите координату для атаки (a0): ");
                string vvod = Console.ReadLine().ToUpper();
                if (vvod.Length == 2 && vvod[0] >= 'A' && vvod[0] <= 'H' && vvod[1] >= '0' && vvod[1] <= '7')
                {
                    int a = vvod[0] - 'A';
                    int b = vvod[1] - '0';
                    if (!pole_bool1[b, a])
                    {
                        pole_bool1[b, a] = true;
                        if (pole1[b, a] == "1" || pole1[b, a] == "2" || pole1[b, a] == "3" || pole1[b, a] == "4")
                        {
                            cnt_kletki_korab1++;
                            isTwoAtaka = true;
                        }
                        WinOrLose();
                    }
                    else
                    {
                        Console.WriteLine("Эта координата уже атакована, попробуйте другую!");
                        InputGamers();
                    }
                }
                else
                {
                    Console.WriteLine("Некорректный ввод!");
                    InputGamers();
                }
            }
        }
        public void WinOrLose()
        {
            if (cnt_kletki_korab2 == 20)
            {
                gameOver = true;
                Console.Clear();
                PrintPublic();
                Console.WriteLine("Игрок №1 выиграл!");
                Exit();
            }
            else if(cnt_kletki_korab1 == 20)
            {
                gameOver = true;
                Console.Clear();
                PrintPublic();
                Console.WriteLine("Игрок №2 выиграл!");
                Exit();
            }
            else if (cnt_kletki_korab1 != 20 && cnt_kletki_korab2 != 20)
            {
                Console.Clear();
                Print();
                if (isTwoAtaka == true)
                {
                    if (isfirst == true) isfirst = true;
                    else isfirst = false;
                    Console.Clear();
                    Print();
                    InputGamers();
                }
                else
                {
                    if (isfirst == true) isfirst = false;
                    else isfirst = true;
                    Console.Write("Нажмите любую клавишу для передачи управления другому игроку: ");
                    Console.ReadKey();
                    Console.Clear();
                    PrintPrivate();
                    Console.WriteLine("Поля заблокированы!");
                    Console.Write("Нажмите любую клавишу для продолжения игры: ");
                    Console.ReadKey();
                    Console.Clear();
                    Print();
                    InputGamers();
                }
            }
        }
        public void Exit()
        {
            Console.Write("Желаете ли сыграть ещё раз? (l/y): ");
            string a = Console.ReadLine();
            switch (a)
            {
                case "l":
                    Array.Clear(pole1, 0, size1 * size2);
                    Array.Clear(pole2, 0, size1 * size2);
                    Array.Clear(pole_bool1, 0, size1 * size2);
                    Array.Clear(pole_bool2, 0, size1 * size2);
                    gameOver = false;
                    cnt_lincor = 1;
                    cnt_creser = 2;
                    cnt_esmins = 3;
                    cnt_cater = 4;
                    gameOver = false;
                    isfirst = true;
                    isTwoAtaka = false;
                    cnt_kletki_korab1 = 0;
                    cnt_kletki_korab2 = 0;
                    Console.Clear();
                    GoGame();
                    break;
                case "y":
                    Array.Clear(pole1, 0, size1 * size2);
                    Array.Clear(pole2, 0, size1 * size2);
                    Array.Clear(pole_bool1, 0, size1 * size2);
                    Array.Clear(pole_bool2, 0, size1 * size2);
                    cnt_lincor = 1;
                    cnt_creser = 2;
                    cnt_esmins = 3;
                    cnt_cater = 4;
                    gameOver = true;
                    isfirst = true;
                    isTwoAtaka = false;
                    cnt_kletki_korab1 = 0;
                    cnt_kletki_korab2 = 0;
                    Console.Clear();
                    break;
                default:
                    Console.WriteLine("Некорректный ввод!");
                    Exit();
                    break;
            }
        }
    }
}
