using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_1
{
    public class ArrayHandler
    {
        public string CompressString(string array)
        {
            StringBuilder stringBuilder = new StringBuilder();
            var charNumber = 0;
            char lastChar = char.MinValue;
           foreach (var item in array)
           {
                if(lastChar == item)
                {
                    charNumber++;
                }
                if(lastChar != item)
                {
                    if(charNumber != 0)
                    {
                        stringBuilder.Append(charNumber.ToString());
                        charNumber = 0;
                    }
                    stringBuilder.Append(item);
                    lastChar = item;
                    charNumber++;
                }
                    

                
           }
           if(charNumber != 1)stringBuilder.Append(charNumber.ToString());
           return stringBuilder.ToString();
        }
        public string DeCompressString(string array)
        {
            var stringBuilder = new StringBuilder();
            var number = 0;
            var lastChar = char.MinValue;
            foreach (var item in array)
            {
                if (!char.IsDigit(item))
                {
                    stringBuilder.Append(item);
                    lastChar = item;
                }
                else if (char.IsDigit(item)) 
                {
                    if (lastChar == char.MinValue) continue;
                    number = int.Parse(item.ToString());
                    number--;
                    for (var i = 0; i < number; i++)
                    {
                        stringBuilder.Append(lastChar);
                    }
                }

            }
            return stringBuilder.ToString();
        }
    }
}
