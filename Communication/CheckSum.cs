using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TractorControl.Communication
{
    public class CheckSum
    {
        string mCheckSum;
        public bool IsValid(ref string sentence)
        {
            try
            {
                //if (!((sentence.Length >= 16) && ('$' == sentence[0])))
                //{
                    
                //    return false;
                //}
                mCheckSum = sentence.Substring(sentence.Length - 2);
                sentence = sentence.Substring(1, sentence.Length - 3);
                String cs = GetChecksum(sentence);
                if (mCheckSum == cs)
                {
                    return true;
                }
            }
            catch (Exception)
            {
                
            }
            return false;
        }

        public string GetChecksum(string sentence)
        {
            // Loop through all chars to get a checksum
            int Checksum = 0;
            foreach (char character in sentence)
            {
                // Is this the first value for the checksum?
                if (Checksum == 0)
                {
                    // Yes. Set the checksum to the value
                    Checksum = Convert.ToByte(character);
                }
                else
                {
                    // No. XOR the checksum with this character's value
                    Checksum = Checksum ^ Convert.ToByte(character);
                }
            }
            return Checksum.ToString("X2");
        }
    }
}
