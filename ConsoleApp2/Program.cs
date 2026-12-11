using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
namespace test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();
            Console.WriteLine("Добро пожаловать! Тест на чифкиф. \nВведите своё имя: ");
            string name = Console.ReadLine();

            bool have_to_play = true;
            string[] test = File.ReadAllLines("test.txt");
            while (have_to_play)
            {
                List<string> questions = GetListInList(test, "q");
                List<string> answers = GetListInList(test, "a");
                double count_correct_answer = 0;
                int questions_Count = questions.Count;

                for (int i = 0; i < questions_Count; i++)
                {
                    int pos = rand.Next(0, questions.Count);
                    Console.WriteLine(questions[pos]);
                    string answer = GetAnswerNumder(0, questions.Count);
                    if (answer == answers[pos])
                    {
                        count_correct_answer++;
                    }
                    questions.RemoveAt(pos);
                    answers.RemoveAt(pos);
                    //Console.WriteLine(pos + " " + answers.Count);
                }

                string result = ResutlsTest(count_correct_answer, questions_Count);
                Console.Write("Многоуважаемый, " + name + " по результатам теста вы " + result);
                Console.WriteLine(". Правильных ответов " + count_correct_answer);
                File.AppendAllText("results.txt", name + " " + result + "\n");

                List<string> playerAnswers = new List<string>() { "Да", "Нет" };
                Console.WriteLine("Хотите изменить тест? (Да/Нет)");
                if (IsYes(playerAnswers))
                {
                    Console.WriteLine("Хотите добавить вопросы? (Да/Нет)");
                    if (IsYes(playerAnswers))
                    {
                        Console.WriteLine("Сколько вопросов хотите добавить?");
                        AddInTest(Convert.ToInt32(GetAnswerNumder(0, int.MaxValue)));
                    }
                    Console.WriteLine("Хотите убрать вопросы? (Да/Нет)");
                    if (IsYes(playerAnswers))
                    {
                        Console.WriteLine("Сколько вопросов хотите убрать?");
                        DeleteInTest(Convert.ToInt32(GetAnswerNumder(0, questions.Count)));
                    }
                    test = File.ReadAllLines("test.txt");
                }
                Console.WriteLine("Хотите узнать все результаты предыдущих игроков? (Да/Нет)");
                if (IsYes(playerAnswers))
                {
                    ShowResuts();
                }
                Console.WriteLine("Хотите сыграть ещё раз? (Да/Нет)");
                have_to_play = IsYes(playerAnswers);
            }
        }
        static void DeleteInTest(int Count)
        {
            if (Count > 0)
            {
                string[] test = File.ReadAllLines("test.txt");
                List<string> questions = GetListInList(test, "q");
                List<string> answers = GetListInList(test, "a");
                Console.WriteLine("Ниже предствленны все ответы и вопросы ввиде (Вопрос - Ответ - индекс)");
                for (int i = 0; i < questions.Count; i++)
                {
                    Console.WriteLine(questions[i] + " " + answers[i] + " " + i);
                }
                Console.WriteLine("Введите " + Count + " индексов на новый строчках");
                List<int> indexs = new List<int>();
                for (int i = 0; i < Count; i++)
                {
                    string str = GetAnswerNumder(0, questions.Count);
                    while (true)
                    {
                        if (indexs.Contains(Convert.ToInt32(str)))
                        {
                            Console.WriteLine("Уже вводили такой индекс!!! Введите ещё раз.");
                        }
                        else
                        {
                            indexs.Add(Convert.ToInt32(str));
                            break;
                        }
                        str = GetAnswerNumder(0, questions.Count - 1);
                    }
                }
                indexs.Sort();
                for (int i = indexs.Count - 1; i >= 0; i--)
                {
                    questions.RemoveAt(indexs[i]);
                }
                for (int i = indexs.Count - 1; i >= 0; i--)
                {
                    answers.RemoveAt(indexs[i]);
                }
                File.WriteAllText("test.txt", answers.Count + "\n");
                File.AppendAllLines("test.txt", questions);
                File.AppendAllLines("test.txt", answers);
            }
            else
            {
                Console.WriteLine("0? ладно");
            }
        }
        static void AddInTest(int Count)
        {
            string[] test = File.ReadAllLines("test.txt");
            List<string> questions = GetListInList(test, "q");
            List<string> answers = GetListInList(test, "a");
            Console.WriteLine("Ответы на вопросы ТОЛЬКО ЧИСЛА!!!!!!!!");
            Console.WriteLine("Вводите строго на разных строках: Вопрос / Ответ.");
            for (int i = 0; i < Count; i++)
            {
                Console.Write("Вопрос: ");
                questions.Add(Console.ReadLine());
                Console.Write("Ответ: ");
                answers.Add(GetAnswerNumder(int.MinValue, int.MaxValue));
            }
            File.WriteAllText("test.txt", answers.Count + "\n");
            File.AppendAllLines("test.txt", questions);
            File.AppendAllLines("test.txt", answers);
        }

        static void ShowResuts()
        {
            Console.WriteLine($"| {"Имя",-20} | {"Результат",-10} |");
            Console.WriteLine("------------------------------------------------------");
            string[] results = File.ReadAllLines("results.txt");
            foreach (string result in results)
            {
                string[] str = result.Split(" ");
                Console.WriteLine($"| {str[0],-20} | {str[1],-10} |");
            }
            Console.WriteLine("------------------------------------------------------");
        }
        static List<string> GetListInList(string[] test, string str)
        {
            int right = int.Parse(test[0]);
            List<string> list = new List<string>();
            int left = 1;
            if (str != "q")
            {
                left += right;
                right += right;
            }
            for (int i = left; i <= right; i++)
            {
                list.Add(test[i]);
            }
            return list;
        }
        static string ResutlsTest(double count_correct_answer, double questions_count)
        {
            if (count_correct_answer == 0)
            {
                return ":)";
            }
            else
            {
                switch (Convert.ToInt32(count_correct_answer / questions_count * 5))
                {
                    case 0: return "Идиот"; break;
                    case 1: return "Кретин"; break;
                    case 2: return "Дурак"; break;
                    case 3: return "Нормис"; break;
                    case 4: return "Талант"; break;
                    case 5: return "Гений"; break;
                    default: return ""; break;
                }
            }
        }
        static string GetAnswerNumder(int L, int R)
        {
            string answer = "?";
            while (true)
            {
                answer = Console.ReadLine();
                int count = 0;
                if (answer[0] == '-')
                {
                    count++;
                }
                for (int i = 0; i < answer.Length; i++)
                {
                    if (answer[i] >= '0' && answer[i] <= '9')
                    {
                        count++;
                    }
                }
                if (count == answer.Length)
                {
                    if (Convert.ToInt32(answer) >= L && Convert.ToInt32(answer) <= R)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Введите число из диапозона " + L + " - " + R + " (включительно оба края)");
                    }
                }
                else
                {
                    Console.WriteLine("Это не число. Попробуй ещё раз.");
                }
            }
            return answer;
        }
        static bool IsYes(List<string> Players_Answer)
        {
            string answer = "?";
            bool result = false;
            while (true)
            {
                answer = Console.ReadLine();
                int count = 0;
                for (int i = 0; i < Players_Answer.Count; i++)
                {
                    if (answer == Players_Answer[i])
                    {
                        if (answer == "Да")
                        {
                            result = true;
                        }
                        count++;
                        break;
                    }
                }
                if (count != 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Этот ответ не является одим из указанных выше вариантов!!!");
                }
            }
            return result;
        }
    }
}
//67_52