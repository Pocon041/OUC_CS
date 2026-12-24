using System;
using SXI_dll;

namespace SXI_Console {
    class Program {
        static void Main(string[] args) {
            Console.WriteLine("请选择语言 (1. 中文 / 2. 英文 / 3. 退出)");
            Console.WriteLine("请输入你的选择：");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Class1.Outinfo_ch();
                    break;
                case 2:
                    Class1.Outinfo_en();
                    break;
                case 3:
                    break;
                default:
                    Console.WriteLine("无效选择！");
                    break;
            }

            //Console.ReadKey();
        }
    }
}

