using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace CourseProject6
{
    internal class permissionsDB
    {
        [Flags]
        enum Roles: int
        {
            User = 1,
            Admin = 1 << 1,
            Developer = 1 << 2,
            Sysadmin = 1 << 3
        };
        private static Roles bitmask = 0;

        public static bool isUser() { return bitmask >= Roles.User; }
        public static bool isAdmin() { return bitmask >= Roles.Admin; }
        public static bool isDeveloper() { return bitmask >= Roles.Developer; }
        public static bool isSysadmin() { return bitmask >= Roles.Sysadmin; }
        public static void init()
        {
            string sql = @"
SELECT
    IS_SRVROLEMEMBER(N'sysadmin')   AS IsSysAdmin,
    IS_MEMBER(N'role_developer')    AS IsDeveloper,
    IS_MEMBER(N'role_admin')        AS IsAdmin,
    IS_MEMBER(N'role_user')         AS IsUser;";

            

            using (var conn = new SqlConnection(Properties.Settings.Default.warehouseConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return;

                    bool IsTrue(string col) => (!reader.IsDBNull(reader.GetOrdinal(col)) && Convert.ToInt32(reader[col]) == 1);

                    if (IsTrue("IsSysAdmin")) bitmask |= Roles.Sysadmin;
                    if (IsTrue("IsAdmin")) bitmask |= Roles.Admin;
                    if (IsTrue("IsDeveloper")) bitmask |= Roles.Developer;
                    if (IsTrue("IsUser")) bitmask |= Roles.User;
                }
            }
        }
    }
}
