using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;
using System.Configuration;

namespace Lesson5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string constr = ConfigurationManager.ConnectionStrings["Company_db"].ConnectionString;
            using (





                 SqlConnection conn = new SqlConnection(constr))
            {
                conn.Open();
                {
                    // addCustomer

                    SqlDataAdapter customer_adapter = new SqlDataAdapter("Select * from dbo.Customers", conn);
                    SqlCommandBuilder cmd_customer = new SqlDataAdapter(customer_adapter);
                    DataSet ds_C = new DataSet();
                    customer_adapter.Fill(ds_C, "Customers");
                    DataTable dt_customer = ds_C.Tables["Customers"];
                    DataRow new_customer = dt_customer.NewRow();
                    new_customer[1] = "New_customer_fn";
                    dt_customer.Rows.Add(new_customer);

                    foreach (DataRow row in dt_customer.Rows)
                    {
                        WriteLine("+++++++++++++");
                    }
                    


                }



            }
            

        }
    }
}
