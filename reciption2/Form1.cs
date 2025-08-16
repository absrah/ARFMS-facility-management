using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace reciption2
{
    public partial class Form1 : Form
    {

        SqlConnection connect;


        public Form1()
        {
            InitializeComponent();


            //connect = new SqlConnection("Data Source=localhost;" +
            //  "Initial Catalog=ARFMS;" +
            //  "Integrated Security=True;");

            string connStr = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            connect = new SqlConnection(connStr);
            connect.Open();

            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            SqlCommand cmd = new SqlCommand("SELECT name FROM sys.tables", connect);
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    //MessageBox.Show(reader.GetString(0));
                    listView1.Items.Add(reader.GetString(0));

                }
            }
        }
    }
}
