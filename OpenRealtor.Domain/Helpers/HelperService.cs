namespace OpenRealtor.Domain.Helpers
{
    public static class HelperService
    {
        public static string GetCurrentTimestampFunction(string provider)
        {
            return provider switch
            {
                "Microsoft.EntityFrameworkCore.SqlServer" => "GETDATE()",          // SQL Server
                "Oracle.EntityFrameworkCore" => "SYSDATE",                          // Oracle
                "Pomelo.EntityFrameworkCore.MySql" or "MySql.EntityFrameworkCore" => "CURRENT_TIMESTAMP", // MySQL
                "Npgsql.EntityFrameworkCore.PostgreSQL" => "CURRENT_TIMESTAMP",     // PostgreSQL
                _ => "GETDATE()" // Varsayılan (MSSQL)
            };
        }


        public static string GetColumnType(string[] types, string provider)
        {
            return provider switch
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
        public static string[] GetStringType(int length)
        {
            return [$"VARCHAR2({length})", $"NVARCHAR({length})", $"VARCHAR({length})", $"VARCHAR({length})"];
        }

        /// <summary>
        /// int veri tipi için oracle, mssql, mysql, postgre uyumlu veri tiplerini döner
        /// </summary>
        /// <returns>Veritabanlarına uygun int veri tipleri</returns>
        public static string[] GetIntType()
        {
            return new[]
            {
        "NUMBER(10)",     // Oracle
        "INT",            // MSSQL
        "INT",            // MySQL
        "INTEGER"         // PostgreSQL
    };
        }

        public static string[] GetLongType()
        {
            // Oracle, MSSQL, MySQL, PostgreSQL
            return ["NUMBER(19)", "BIGINT", "BIGINT", "BIGINT"];
        }

        public static string[] GetLongStringType()
        {
            return ["CLOB", "NVARCHAR(MAX)", "LONGTEXT", "TEXT"];
        }

        public static string[] GetDecimalType(int p, int s)
        {
            return [$"NUMBER({p},{s})", $"DECIMAL({p},{s})", $"DECIMAL({p},{s})", $"DECIMAL({p},{s})"];
        }

        public static string[] GetOnlyDateType()
        {
            return ["TIMESTAMP(0)", "DATETIME2(0)", "DATETIME", "DATE"];
        }


        public static string[] GetDatetimeType()
        {
            return ["TIMESTAMP(0)", "DATETIME2(0)", "DATETIME", "TIMESTAMP(0) without time zone"];
        }

        public static string[] GetTimestampType()
        {
            return ["TIMESTAMP(7)", "DATETIME2(7)", "DATETIME(6)", "TIMESTAMP without time zone"];
        }

        public static string[] GetVarBinaryType()
        {
            return ["BLOB",           // Oracle
                    "VARBINARY(MAX)", // MSSQL
                    "LONGBLOB",       // MySQL
                    "BYTEA"           // PostgreSQL
                          ];
        }
    }
}
