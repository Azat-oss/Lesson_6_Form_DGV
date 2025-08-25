using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;


namespace Ado_net_123
{
    public class Program
    {
        static void Main(string[] args)
        {
            string constr = ConfigurationManager.ConnectionStrings["Company_db"].ConnectionString;
            using (
                
                
                
                
                
                SqlConnection conn = new SqlConnection(constr))
            {
                conn.Open();
                {
                    string sqlcommand = "select * from Employee";
                    SqlCommand cmd = new SqlCommand(sqlcommand, conn);
                    SqlDataReader dr;
                    dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                       
                        Console.WriteLine($"{dr["EmployeeID"],4} {dr["LastName"],15} {dr["Salary"],15} ");
                    }

                    Console.WriteLine("++++++++++++");
                    dr.Close();


                }



            }




        }
    }
}
