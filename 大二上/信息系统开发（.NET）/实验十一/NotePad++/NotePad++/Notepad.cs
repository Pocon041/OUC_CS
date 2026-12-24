using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace NotePad__
{
    public class Notepad
    {
        public bool isSaved = false;
        public bool openinDrive = false;
        public int count =0;
        //public string clipboard = "";
        public void CountWord(string text)
        {
            int wordCount = Regex.Matches(text, @"\b[a-zA-Z]+\b").Count;

            //计算中文字符数量  
            int chineseCount = Regex.Matches(text, @"[\u4e00-\u9fa5]").Count;

            //计算数字字符数量  
            int numberCount = Regex.Matches(text, @"\d").Count;

            //总字数  
            count = wordCount + chineseCount + numberCount;
        }
    }
}
