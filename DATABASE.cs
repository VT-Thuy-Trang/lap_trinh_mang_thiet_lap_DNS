using Oracle.ManagedDataAccess;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace prj_cuoiky_ltm
{
    public static class DATABASE
    {
        static OracleConnection conn;
        static string Host;
        static string Port;
        static string Username;
        static string Password;
        static string SID;

        public static void setDB(string host, string port, string SID, string username, string password)
        {
            DATABASE.Host = host;
            DATABASE.Port = port;
            DATABASE.Username = username;
            DATABASE.Password = password;
            DATABASE.SID = SID;
        }

        public static void connect()
        {
            try
            {
                string sysconn = "";
                if (Username.ToUpper().Equals("SYS"))
                {
                    sysconn = "DBA privilege=SYSDBA;";
                }
                string connstr = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP) (HOST={Host}) (PORT={Port})) (CONNECT_DATA=(SERVER=DEDICATED) (SERVICE_NAME={SID})));User Id={Username}; Password={Password};" + sysconn;

                conn = new OracleConnection(connstr);

                conn.ConnectionString = connstr;

                conn.Open();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
            }
        }

        public static OracleConnection get_connet()
        {
            try
            {
                if (conn != null && conn.State == System.Data.ConnectionState.Broken)
                {
                    try { conn.Close(); } catch { }
                    conn = null;
                }
                if (conn == null || conn.State != System.Data.ConnectionState.Open)
                {
                    connect();
                }
                return conn;
            }
            catch (Exception e)
            {
                MessageBox.Show("Error" + e.Message);
                return null;
            }
        }

        public static bool checkUsername(string username)
        {
            string query = "SELECT COUNT(1) FROM \"User\" WHERE UPPER(tenDangNhap) = UPPER(:userParam)";
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return false;
                }

                using (OracleCommand cmd = new OracleCommand(query, NewConn))
                {
                    cmd.Parameters.Add(new OracleParameter("userParam", username.Trim()));

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        int count = Convert.ToInt32(result);

                        return count > 0;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error in check user name: " + e.Message);
                return false;
            }
            return false;
        }

        public static bool checkEmail(string mail)
        {
            string query = "SELECT COUNT(1) FROM \"User\" WHERE Email = :mailParam";
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return false;
                }

                using (OracleCommand cmd = new OracleCommand(query, NewConn))
                {
                    cmd.Parameters.Add(new OracleParameter("mailParam", mail.Trim()));

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        int count = Convert.ToInt32(result);
                        return count > 0;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error in check email: " + e.Message);
                return false;
            }
            return false;
        }


        public static bool checkPassword(string password, string username)
        {
            string hashPass = Crypto.ToSHA256(password);
            string query = "SELECT matkhau FROM \"User\" WHERE UPPER(tenDangNhap) = UPPER(:userParam)";
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return false;
                }

                using (OracleCommand cmd = new OracleCommand(query, NewConn))
                {
                    cmd.Parameters.Add(new OracleParameter("userParam", username.Trim()));

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string resultStr = Convert.ToString(result);
                        return resultStr.Equals(hashPass);
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return false;
            }
            return false;
        }


        public static bool InsertNewUs(string tenDangNhap, string matkhau, string email)
        {
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return false;
                }
                // Sinh ID an toàn mặc định với tiền tố 'U'
                string newUserId = GenerateCustomId("\"User\"", "iduser", "U");

                string hashedPassword = Crypto.ToSHA256(matkhau);

                string queryInsert = "INSERT INTO \"User\" (IDuser, tenDangNhap, matKhau, Email, NgayTaoTaiKhoan) " +
                                     "VALUES (:id, :ten, :mk, :email, :ngay)";

                using (OracleCommand cmdInsert = new OracleCommand(queryInsert, NewConn))
                {
                    cmdInsert.Parameters.Add(new OracleParameter("id", newUserId));
                    cmdInsert.Parameters.Add(new OracleParameter("ten", tenDangNhap.Trim()));
                    cmdInsert.Parameters.Add(new OracleParameter("mk", hashedPassword)); // Lưu mật khẩu đã hash
                    cmdInsert.Parameters.Add(new OracleParameter("email", email.Trim()));
                    cmdInsert.Parameters.Add(new OracleParameter("ngay", OracleDbType.Date)).Value = DateTime.Now;

                    int rowsAffected = cmdInsert.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return false;
            }
        }

        public static bool updatePass(string username, string password)
        {
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return false;
                }
                string query = "UPDATE \"User\" SET matkhau = :matkhauParam WHERE tenDangNhap = :userParam";
                using (OracleCommand cmd = new OracleCommand(query, NewConn))
                {
                    string hashpass = Crypto.ToSHA256(password);

                    cmd.Parameters.Add(new OracleParameter("matkhauParam", hashpass));
                    cmd.Parameters.Add(new OracleParameter("userParam", username.Trim()));

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return false;
            }
        }

        public static string GetUsernameID(string username)
        {
            string query = "SELECT IDuser FROM \"User\" WHERE UPPER(tenDangNhap) = UPPER(:userParam)";
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return null;
                }

                using (OracleCommand cmd = new OracleCommand(query, NewConn))
                {
                    cmd.Parameters.Add(new OracleParameter("userParam", username.Trim()));

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string resultStr = Convert.ToString(result);
                        return resultStr.Trim(); ;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return null;
            }
            return null;
        }

        public static string GetUsername(string ID)
        {
            string query = "SELECT tendangnhap FROM \"User\" WHERE UPPER(IDUser) = UPPER(:userParam)";
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return null;
                }

                using (OracleCommand cmd = new OracleCommand(query, NewConn))
                {
                    cmd.Parameters.Add(new OracleParameter("userParam", ID.Trim()));

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string resultStr = Convert.ToString(result);
                        return resultStr;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return null;
            }
            return null;
        }

        public static string GetGmail(string username)
        {
            string query = "SELECT Email FROM \"User\" WHERE UPPER(tenDangNhap) = UPPER(:userParam)";
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return null;
                }

                using (OracleCommand cmd = new OracleCommand(query, NewConn))
                {
                    cmd.Parameters.Add(new OracleParameter("userParam", username.Trim()));

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string resultStr = Convert.ToString(result);
                        return resultStr;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return null;
            }
            return null;
        }

        public static DateTime GetCreatedTime(string username)
        {
            string query = "SELECT NgayTaoTaiKhoan FROM \"User\" WHERE UPPER(tenDangNhap) = UPPER(:userParam)";
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return DateTime.UtcNow;
                }

                using (OracleCommand cmd = new OracleCommand(query, NewConn))
                {
                    cmd.Parameters.Add(new OracleParameter("userParam", username.Trim()));

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        DateTime resultStr = Convert.ToDateTime(result);
                        return resultStr;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return DateTime.UtcNow;
            }
            return DateTime.UtcNow;
        }

        public static bool updateUserInfor(string id, string gmail, string username)
        {
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return false;
                }
                string query = "UPDATE \"User\" SET tendangnhap = :tendangnhapParam, Email = :mailParam WHERE tenDangNhap = :IDParam";
                using (OracleCommand cmd = new OracleCommand(query, NewConn))
                {

                    cmd.Parameters.Add(new OracleParameter("tendangnhapParam", username.Trim()));

                    cmd.Parameters.Add(new OracleParameter("mailParam", gmail.Trim()));

                    cmd.Parameters.Add(new OracleParameter("IDParam", id));

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return false;
            }
        }

        public static DataTable GetSearchHistory(string id)
        {
            string query = "SELECT ThoiGian, TenMien, iddiachi FROM DiaChi WHERE IDUser = :IDUserParam";
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return null;
                }

                using (OracleCommand cmd = new OracleCommand(query, NewConn))
                {
                    cmd.Parameters.Add(new OracleParameter("IDUserParam", id.Trim()));
                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return null;
            }
            return null;
        }

        public static string InsertNewSearchHistory(string id, string Domain, DateTime time)
        {
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return "";
                }
                // Sinh ID an toàn mặc định với tiền tố 'DC'
                string newUserId = GenerateCustomId("diachi", "iddiachi", "DC");

                string queryInsert = "INSERT INTO DiaChi (IDDiaChi, IDUser, TenMien, ThoiGian) " +
                                     "VALUES (:iddiachi, :iduser, :tenmien, :thoigian)";

                using (OracleCommand cmdInsert = new OracleCommand(queryInsert, NewConn))
                {
                    cmdInsert.Parameters.Add(new OracleParameter("iddiachi", newUserId));
                    cmdInsert.Parameters.Add(new OracleParameter("iduser", id));
                    cmdInsert.Parameters.Add(new OracleParameter("tenmien", Domain));
                    cmdInsert.Parameters.Add(new OracleParameter("thoigian", time));
                    int rowsAffected = cmdInsert.ExecuteNonQuery();
                    return newUserId;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return "";
            }
        }

        private static string GenerateCustomId(string table, string column, string prefix)
        {
            int newIdNumber = 1;
            string sql = $"SELECT NVL(MAX(TO_NUMBER(REGEXP_SUBSTR({column}, '[0-9]+'))), 0) FROM {table}";
            OracleConnection NewConn = get_connet();
            if (NewConn != null)
            {
                using (OracleCommand cmd = new OracleCommand(sql, NewConn))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        newIdNumber = Convert.ToInt32(result) + 1;
                }
            }

            return prefix + newIdNumber.ToString("D6");
        }


        public static string InsertThongTin(string idDiaChi, string Log)
        {
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return "";
                }
                //int newIdNumber = 1; // Mặc định là 1 nếu bảng rỗng
                //string queryMaxId = "SELECT MAX(TO_NUMBER(SUBSTR(id_tti, 2))) FROM thongtin";

                //using (OracleCommand cmdMaxId = new OracleCommand(queryMaxId, NewConn))
                //{


                //    object result = cmdMaxId.ExecuteScalar();
                //    if (result != null && result != DBNull.Value)
                //    {
                //        newIdNumber += Convert.ToInt32(result);
                //    }
                //}

                string newUserId = GenerateCustomId("thongtin", "id_tti", "TT");

                string queryInsert = "INSERT INTO thongtin (id_tti, iddiachi, thongtinhienthi) " +
                                     "VALUES (:id_thongTin, :id_diachi, :ttHienThi)";

                using (OracleCommand cmdInsert = new OracleCommand(queryInsert, NewConn))
                {
                    cmdInsert.Parameters.Add(new OracleParameter("id_thongTin", newUserId));
                    cmdInsert.Parameters.Add(new OracleParameter("id_diachi", idDiaChi));
                    cmdInsert.Parameters.Add("ttHienThi", OracleDbType.NClob).Value = Log;
                    int rowsAffected = cmdInsert.ExecuteNonQuery();
                    return newUserId;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return "";
            }
        }

        public static DataTable GetThongTin(string IDDIACHI)
        {
            string query = "SELECT thongtinhienthi FROM thongtin WHERE iddiachi = :IDDiachiParam";
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return null;
                }

                using (OracleCommand cmd = new OracleCommand(query, NewConn))
                {
                    cmd.Parameters.Add(new OracleParameter("IDDiachiParam", IDDIACHI.Trim()));
                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return null;
            }
            return null;
        }

        public static string GetIDTT(string IDDIACHI)
        {
            string query = "SELECT id_tti FROM thongtin WHERE iddiachi = :IDDiachiParam FETCH FIRST 1 ROW ONLY";
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return null;
                }

                using (OracleCommand cmd = new OracleCommand(query, NewConn))
                {
                    cmd.Parameters.Add(new OracleParameter("IDDiachiParam", IDDIACHI.Trim()));
                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            return dt.Rows[0]["id_tti"].ToString();
                        }

                        return null;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return null;
            }
        }


        public static bool InsertBasicInformation(string idThongTin, string domainName, int numA, int numAAAA, int numMX, int numTXT, int numNS)
        {
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return false;
                }
                if (string.IsNullOrWhiteSpace(idThongTin))
                {
                    MessageBox.Show("Invalid idThongTin: cannot be null or empty.");
                    return false;
                }
                //int newIdNumber = 1; // Mặc định là 1 nếu bảng rỗng
                //string queryMaxId = "SELECT MAX(TO_NUMBER(SUBSTR(id_bi, 2))) FROM basicinformation";

                //using (OracleCommand cmdMaxId = new OracleCommand(queryMaxId, NewConn))
                //{


                //    object result = cmdMaxId.ExecuteScalar();
                //    if (result != null && result != DBNull.Value)
                //    {
                //        newIdNumber += Convert.ToInt32(result);
                //    }
                //}

                string newUserId = GenerateCustomId("basicinformation", "id_bi", "BI");

                string queryInsert = "INSERT INTO basicinformation (id_bi, id_tti, domain_name, totalarecord, totalaaaarecord, totalmxrecord, totalnsrecord, totaltxtrecord) " +
                                     "VALUES (:id_BI, :id_TTI, :domain_nameParam, :aParam, :AAAAParam, :MXParam, :NSParam, :TXTParam)";


                using (OracleCommand cmdInsert = new OracleCommand(queryInsert, NewConn))
                {
                    cmdInsert.Parameters.Add(new OracleParameter("id_BI", newUserId));
                    cmdInsert.Parameters.Add(new OracleParameter("id_TTI", idThongTin));
                    cmdInsert.Parameters.Add(new OracleParameter("domain_nameParam", domainName));
                    cmdInsert.Parameters.Add(new OracleParameter("aParam", numA));
                    cmdInsert.Parameters.Add(new OracleParameter("AAAAParam", numAAAA));
                    cmdInsert.Parameters.Add(new OracleParameter("MXParam", numMX));
                    cmdInsert.Parameters.Add(new OracleParameter("NSParam", numNS));
                    cmdInsert.Parameters.Add(new OracleParameter("TXTParam", numTXT));
                    int rowsAffected = cmdInsert.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return false;
            }
        }

        public static DataTable GetBasicInformation(string idThongTin)
        {
            string query = "SELECT domain_name, totalarecord, totalaaaarecord, totalmxrecord, totalnsrecord,  totaltxtrecord FROM basicinformation WHERE id_tti = :id_TTI";
            try
            {
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return null;
                }

                using (OracleCommand cmd = new OracleCommand(query, NewConn))
                {
                    cmd.Parameters.Add(new OracleParameter("id_TTI", idThongTin.Trim()));
                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message);
                return null;
            }
            return null;
        }

        public static bool InsertA_AAAARecord(string idTTI, bool af, string ip,
                                      string country, string city,
                                      double lat, double lon)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idTTI))
                {
                    MessageBox.Show("Invalid idTTI: cannot be null or empty.");
                    return false;
                }
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return false;
                }
                string newId = GenerateCustomId("a_aaaarecord", "id_a_aaaarecord", "AR");

                string sql = @"INSERT INTO a_aaaarecord
                           (id_a_aaaarecord, id_tti, addressfamily, ip, country, city, lat, lon)
                           VALUES (:id, :tti, :af, :ip, :country, :city, :lat, :lon)";

                using (OracleCommand cmd = new OracleCommand(sql, NewConn))
                {
                    cmd.Parameters.Add("id", newId);
                    cmd.Parameters.Add("tti", idTTI);
                    cmd.Parameters.Add("af", af ? 1 : 0);
                    cmd.Parameters.Add("ip", ip);
                    cmd.Parameters.Add("country", country);
                    cmd.Parameters.Add("city", city);
                    cmd.Parameters.Add("lat", lat.ToString());
                    cmd.Parameters.Add("lon", lon.ToString());

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static DataTable GetA_AAAARecord(string idTTI)
        {
            string sql = @"SELECT * FROM a_aaaarecord WHERE id_tti = :tti";

            OracleConnection NewConn = get_connet();
            if (NewConn == null)
            {
                return null;
            }
            using (OracleCommand cmd = new OracleCommand(sql, NewConn))
            {
                cmd.Parameters.Add("tti", idTTI);
                using (OracleDataAdapter ad = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    return dt;
                }
            }
        }

        public static DataTable GetA_Record(string idTTI)
        {
            string sql = @"SELECT ip, country, city, lat, lon FROM a_aaaarecord WHERE id_tti = :tti AND addressfamily = 0";

            OracleConnection NewConn = get_connet();
            if (NewConn == null)
            {
                return null;
            }
            using (OracleCommand cmd = new OracleCommand(sql, NewConn))
            {
                cmd.Parameters.Add("tti", idTTI);
                using (OracleDataAdapter ad = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    return dt;
                }
            }
        }

        public static DataTable GetAAAA_Record(string idTTI)
        {
            string sql = @"SELECT ip, country, city, lat, lon FROM a_aaaarecord WHERE id_tti = :tti AND addressfamily = 1";

            OracleConnection NewConn = get_connet();
            if (NewConn == null)
            {
                return null;
            }
            using (OracleCommand cmd = new OracleCommand(sql, NewConn))
            {
                cmd.Parameters.Add("tti", idTTI);
                using (OracleDataAdapter ad = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    return dt;
                }
            }
        }
        public static bool InsertMXNSTXTRecord(string idTTI, string type, string value)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idTTI))
                {
                    MessageBox.Show("Invalid idTTI: cannot be null or empty.");
                    return false;
                }
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return false;
                }
                string newId = GenerateCustomId("mx_ns_txt_record", "id_record", "MR");

                string sql = @"INSERT INTO mx_ns_txt_record
                           (id_record, id_tti, recordtype, recordvalue)
                           VALUES (:id, :tti, :type, :value)";

                using (OracleCommand cmd = new OracleCommand(sql, NewConn))
                {
                    cmd.Parameters.Add("id", newId);
                    cmd.Parameters.Add("tti", idTTI);
                    cmd.Parameters.Add("type", type);
                    cmd.Parameters.Add("value", value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static DataTable GetMXNSTXTRecord(string idTTI)
        {
            string sql = @"SELECT recordtype, recordvalue
                   FROM mx_ns_txt_record
                   WHERE id_tti = :tti";

            OracleConnection NewConn = get_connet();
            if (NewConn == null)
            {
                return null;
            }
            using (OracleCommand cmd = new OracleCommand(sql, NewConn))
            {
                cmd.Parameters.Add("tti", idTTI);
                using (OracleDataAdapter ad = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    return dt;
                }
            }
        }

        public static DataTable GetMXRecord(string idTTI)
        {
            string sql = @"SELECT recordvalue
                   FROM mx_ns_txt_record
                   WHERE id_tti = :tti AND recordtype = 'MX'";

            OracleConnection NewConn = get_connet();
            if (NewConn == null)
            {
                return null;
            }
            using (OracleCommand cmd = new OracleCommand(sql, NewConn))
            {
                cmd.Parameters.Add("tti", idTTI);
                using (OracleDataAdapter ad = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    return dt;
                }
            }
        }

        public static DataTable GetNSRecord(string idTTI)
        {
            string sql = @"SELECT recordvalue
                   FROM mx_ns_txt_record
                   WHERE id_tti = :tti AND recordtype = 'NS'";

            OracleConnection NewConn = get_connet();
            if (NewConn == null)
            {
                return null;
            }
            using (OracleCommand cmd = new OracleCommand(sql, NewConn))
            {
                cmd.Parameters.Add("tti", idTTI);
                using (OracleDataAdapter ad = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    return dt;
                }
            }
        }

        public static DataTable GetTXTRecord(string idTTI)
        {
            string sql = @"SELECT recordvalue
                   FROM mx_ns_txt_record
                   WHERE id_tti = :tti AND recordtype = 'TXT'";

            OracleConnection NewConn = get_connet();
            if (NewConn == null)
            {
                return null;
            }
            using (OracleCommand cmd = new OracleCommand(sql, NewConn))
            {
                cmd.Parameters.Add("tti", idTTI);
                using (OracleDataAdapter ad = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    return dt;
                }
            }
        }
        public static bool InsertAdditionalInfo(string idTTI, string type, string value)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idTTI))
                {
                    MessageBox.Show("Invalid idTTI: cannot be null or empty.");
                    return false;
                }
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return false;
                }
                string newId = GenerateCustomId("additionalinfo", "id_additionalinfo", "AI");

                string sql = @"INSERT INTO additionalinfo
                           (id_additionalinfo, id_tti, infotype, infovalue)
                           VALUES (:id, :tti, :type, :val)";

                using (OracleCommand cmd = new OracleCommand(sql, NewConn))
                {
                    cmd.Parameters.Add("id", newId);
                    cmd.Parameters.Add("tti", idTTI);
                    cmd.Parameters.Add("type", type);
                    cmd.Parameters.Add("val", OracleDbType.NClob).Value = value;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static DataTable GetAdditionalInfo(string idTTI)
        {
            string sql = @"SELECT infotype, infovalue FROM additionalinfo WHERE id_tti = :tti";

            OracleConnection NewConn = get_connet();
            if (NewConn == null)
            {
                return null;
            }
            using (OracleCommand cmd = new OracleCommand(sql, NewConn))
            {
                cmd.Parameters.Add("tti", idTTI);
                using (OracleDataAdapter ad = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    return dt;
                }
            }
        }

        public static string GetFrameworkAdditionalInfo(string idTTI)
        {
            string sql = @"SELECT infovalue FROM additionalinfo WHERE id_tti = :tti AND infotype = 'Framework'";

            OracleConnection NewConn = get_connet();
            if (NewConn == null)
            {
                return null;
            }
            using (OracleCommand cmd = new OracleCommand(sql, NewConn))
            {
                cmd.Parameters.Add("tti", idTTI);
                using (OracleDataAdapter ad = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0]["infovalue"].ToString();
                    }
                    return null;
                }
            }
        }

        public static string GetFirewallAdditionalInfo(string idTTI)
        {
            string sql = @"SELECT infovalue FROM additionalinfo WHERE id_tti = :tti AND infotype = 'Firewall'";

            OracleConnection NewConn = get_connet();
            if (NewConn == null)
            {
                return null;
            }
            using (OracleCommand cmd = new OracleCommand(sql, NewConn))
            {
                cmd.Parameters.Add("tti", idTTI);
                using (OracleDataAdapter ad = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0]["infovalue"].ToString();
                    }
                    return null;
                }
            }
        }

        public static String GetWhoIsAdditionalInfo(string idTTI)
        {
            string sql = @"SELECT infovalue FROM additionalinfo WHERE id_tti = :tti AND infotype = 'WhoIs'";

            OracleConnection NewConn = get_connet();
            if (NewConn == null)
            {
                return null;
            }
            using (OracleCommand cmd = new OracleCommand(sql, NewConn))
            {
                cmd.Parameters.Add("tti", idTTI);
                using (OracleDataAdapter ad = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0]["infovalue"].ToString();
                    }
                    return null;
                }
            }
        }
        public static bool InsertSubdomain(string idTTI, string host, string ip, string asn, string asnName, string revip)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idTTI))
                {
                    MessageBox.Show("Invalid idTTI: cannot be null or empty.");
                    return false;
                }
                OracleConnection NewConn = get_connet();
                if (NewConn == null)
                {
                    return false;
                }
                string newId = GenerateCustomId("subdomain", "id_subdomain", "SD");

                string sql = @"INSERT INTO subdomain
                           (id_subdomain, id_tti, hostdomain, ip, asn, asnname, revip)
                           VALUES (:id, :tti, :host, :ip, :asn, :asnname, :revip)";

                using (OracleCommand cmd = new OracleCommand(sql, NewConn))
                {
                    cmd.Parameters.Add("id", newId);
                    cmd.Parameters.Add("tti", idTTI);
                    cmd.Parameters.Add("host", host);
                    cmd.Parameters.Add("ip", ip);
                    cmd.Parameters.Add("asn", asn);
                    cmd.Parameters.Add("asnname", asnName);
                    cmd.Parameters.Add("revip", revip);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static DataTable GetSubdomain(string idTTI)
        {
            string sql = @"SELECT hostdomain, ip, asn, asnname, revip 
                   FROM subdomain 
                   WHERE id_tti = :tti";

            OracleConnection NewConn = get_connet();
            if (NewConn == null)
            {
                return null;
            }
            using (OracleCommand cmd = new OracleCommand(sql, NewConn))
            {
                cmd.Parameters.Add("tti", idTTI);
                using (OracleDataAdapter ad = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    return dt;
                }
            }
        }


    }
}

