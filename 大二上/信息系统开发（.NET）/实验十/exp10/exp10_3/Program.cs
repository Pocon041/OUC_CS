using System;
using System.Text.RegularExpressions;

namespace AverageSalaryProgram
{

    class Program
    {
        

        public static bool IsValidSalary(string input)
        {
            string pattern = @"^\d+(\.\d{1,2})?$";
            return Regex.IsMatch(input, pattern);
        }

        static void Main(string[] args)
        {
            double[] salaries = new double[10];
            int count = 0;
            double totalSalary = 0;

            while (count < 10)
            {
                try
                {
                    Console.Write($"请输入第{count + 1}个教师的工资: ");
                    string input = Console.ReadLine();

                    if (IsValidSalary(input))
                    {
                        double salary = double.Parse(input);
                        salaries[count] = salary;
                        totalSalary += salary;
                        count++;
                    }
                    else
                    {
                        throw new Exception($"输入的\"{input}\"无效，请输入最多两位小数的正数");
                    }
                }
                catch (IndexOutOfRangeException ex)
                {
                    Console.WriteLine("错误: 超过了允许输入的教师数量。");
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"发生错误: {ex.Message}");
                }
            }

            if (count == 10)
            {
                double averageSalary = totalSalary / 10;
                Console.WriteLine($"10个教师的平均工资是: {averageSalary:F2}");
            }
            else
            {
                Console.WriteLine("没有足够的有效数据来计算平均工资。");
            }
        }
    }
}