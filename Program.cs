// Decompiled with JetBrains decompiler
// Type: PrintBase64PDF.Program
// Assembly: PrintBase64PDF, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9E71BFEC-7E3E-4C63-A320-82A775AA4D08
// Assembly location: C:\Users\Huon Fraser\Downloads\pdf printing\DownloadBase64PDF.exe

using System;
using System.Data.SqlClient;
using System.IO;

namespace PrintBase64PDF
{
    public class Program
    {
    /***
     * Print a PDF from a base64 encoded string, where the string is taken from t_order_consignment_label
     * 
     * 
     * 
     */
        public static void Main(string[] args)
        {
            Console.WriteLine("DEBUG: Starting PrintBase64PDF");

            string httpUID = args[0];
            string path = args[1];
            string sqlServer = args[2];
            string sqlDatabase = args[3];
            string sqlUserID = args[4];
            string sqlPassword = args[5];


            byte[] bytes = Convert.FromBase64String(Program.SQLSelectEncodedPDF(httpUID, sqlServer, sqlDatabase, sqlUserID, sqlPassword));
            File.WriteAllBytes(path, bytes);
        }

        public static string SQLSelectEncodedPDF(
          string httpUID,
          string sqlServer,
          string sqlDatabase,
          string sqlUserID,
          string sqlPassword)
        {
            string str = "";
            using (SqlConnection connection = new SqlConnection(string.Format("Server={0};Database={1};User Id={2};Password={3};MultipleActiveResultSets=true;", (object)sqlServer, (object)sqlDatabase, (object)sqlUserID, (object)sqlPassword)))
            {
                SqlCommand sqlCommand = new SqlCommand("SELECT output FROM t_order_consignment_label WITH (NOLOCK) WHERE con_label_id = @httpUID", connection);
                sqlCommand.Parameters.AddWithValue("@httpUID", (object)httpUID);
                connection.Open();
                try
                {
                    str = (string)sqlCommand.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }
            }
            Console.WriteLine("DEBUG - see base 64 below");
            Console.WriteLine(str);
            return str;
        }
    }

}