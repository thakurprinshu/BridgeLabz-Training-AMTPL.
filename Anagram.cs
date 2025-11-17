using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace revstring
{
    internal class Anagram
    {
        public static bool IsAnagram(string s1, string s2)
        {

            s1 = new string(s1.ToLower().Where(char.IsLetterOrDigit).ToArray());
            s2 = new string(s2.ToLower().Where(char.IsLetterOrDigit).ToArray());


            if (s1.Length != s2.Length)
                return false;


            return s1.OrderBy(c => c).SequenceEqual(s2.OrderBy(c => c));
        }
    }
}

