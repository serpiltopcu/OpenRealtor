using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Interfaces;

namespace OpenRealtor.Domain.Helpers
{
    public class HelperService(DbContext context) : IHelperService
    {
        private readonly string _databaseProvider = context.Database.ProviderName;

        public string GetCurrentTimestampFunction()
        {
            return _databaseProvider switch
            {
                "Microsoft.EntityFrameworkCore.SqlServer" => "GETDATE()",          // SQL Server
                "Oracle.EntityFrameworkCore" => "SYSDATE",                          // Oracle
                "Pomelo.EntityFrameworkCore.MySql" or "MySql.EntityFrameworkCore" => "CURRENT_TIMESTAMP", // MySQL
                "Npgsql.EntityFrameworkCore.PostgreSQL" => "CURRENT_TIMESTAMP",     // PostgreSQL
                _ => "GETDATE()" // Varsayılan (MSSQL)
            };
        }


        public string GetColumnType(string[] types)
        {
            return _databaseProvider switch
            {
                "Oracle.EntityFrameworkCore" => types[0],
                "Microsoft.EntityFrameworkCore.SqlServer" => types[1],
                "Pomelo.EntityFrameworkCore.MySql" or "MySql.EntityFrameworkCore" => types[2],
                "Npgsql.EntityFrameworkCore.PostgreSQL" => types[3],
                _ => types[2]
            };
        }

        /// <summary>
        /// oracle, mssql, mysql, postgre
        /// </summary>
        /// <returns></returns>
        public string[] GetStringType()
        {
            return ["VARCHAR2", "NVARCHAR", "VARCHAR", "VARCHAR"];
        }

        public string[] GetLongStringType()
        {
            return ["CLOB", "NVARCHAR(MAX)", "LONGTEXT", "TEXT"];
        }

        public string[] GetDecimalType(int p, int s)
        {
            return [$"NUMBER({p},{s})", $"DECIMAL({p},{s})", $"DECIMAL({p},{s})", $"DECIMAL({p},{s})"];
        }

        public string[] GetDatetimeType()
        {
            return ["TIMESTAMP(0)", "DATETIME2(0)", "DATETIME", "DATETIME"];
        }

        public string[] GetTimestampType()
        {
            return ["TIMESTAMP(7)", "DATETIME2(7)", "DATETIME(6)", "TIMESTAMPTZ"];
        }

        public string[] GetVarBinaryType()
        {
            return ["VARBINARY(MAX)", "BLOB", "LONGBLOB", "BYTEA"];
        }
    }
}
