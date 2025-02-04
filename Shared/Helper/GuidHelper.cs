using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Helper
{
    public static class GuidHelper
    {
        public static Guid? OracleToDotNetGuidParse(string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                try
                {
                    byte[] bytes = ParseHex(text.Replace("-", ""));
                    Guid guid = new Guid(bytes);
                    return Guid.Parse(guid.ToString("N").ToUpperInvariant());
                }
                finally
                {
                }

            }
            return null;
        }
 
    public static byte[] ParseHex(string text)
    {
        // Not the most efficient code in the world, but
        // it works...
        byte[] ret = new byte[text.Length / 2];
        for (int i = 0; i < ret.Length; i++)
        {
            ret[i] = Convert.ToByte(text.Substring(i * 2, 2), 16);
        }
        return ret;
    }
   }
}
