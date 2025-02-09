using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Interfaces
{
    public interface IHelperService
    {
        string GetCurrentTimestampFunction();
        string GetColumnType(string[] types);
        string[] GetStringType();
        string[] GetLongStringType();
        string[] GetDecimalType(int p, int s);
        string[] GetDatetimeType();
        string[] GetTimestampType();
        string[] GetVarBinaryType();
    }
}
