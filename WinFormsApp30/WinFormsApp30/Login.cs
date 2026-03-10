using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp30
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string UserName = txtUserName.Text.Trim();
            string Password = txtPassword.Text.Trim();

            DBConnect db = new DBConnect();


            try
            {

                db.Open();
                string query = "SELECT COUNT(*) FROM student_list where UserName=@usernameValue and Password=@PasswordValue";
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@UserNameValue", UserName);
                cmd.Parameters.AddWithValue("@UserNameValue", Password);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 0)
                {
                    MessageBox.Show("Wrong UserName or Password");
                }

                else
                {
                    MessageBox.Show("Login Succesfully");
                    this.Hide();

                }
            }

            catch
            {
                MessageBox.Show("Something went Wrong");
            }

            finally
            {
                db.Close();
            }


        }
    }

}
               
             
               
            
           
               