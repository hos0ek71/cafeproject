namespace CafeProject
{
    public static class DBConn
    {
        public static string GetConnectionString()
        {
            return "User Id = luxy123; Password = 1111; Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=xe)));";
        }
    }
}