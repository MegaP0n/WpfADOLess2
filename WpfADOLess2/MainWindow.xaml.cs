using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfADOLess2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        SqlConnection conn = null;
        DataTable table = null;
        public MainWindow()
        {
            InitializeComponent();
            ConnectionOptions();
        }
        public void ConnectionOptions()
        {
            var connString = @"Server=(localdb)\MSSQLLocalDB;Database=Academy;Trusted_Connection=True;";
            conn = new SqlConnection(connString);
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                conn.Open();
                MessageBox.Show("Подключение установлено!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (conn != null && conn.State == ConnectionState.Open)
            {
                conn.Close();
                MessageBox.Show("Подключение закрыто.");
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (conn == null || conn.State != ConnectionState.Open) return;

            var cmdText = @"SELECT * FROM Students;";
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = cmdText;

            FillTable(cmd);
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            if (conn == null || conn.State != ConnectionState.Open) return;

            int paramAge = int.Parse(textBox.Text);

            var cmdText = @"SELECT * FROM Students WHERE Age > @p1;";
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = cmdText;

            SqlParameter param = new SqlParameter();
            param.ParameterName = "@p1";
            param.SqlDbType = SqlDbType.Int;
            param.Value = paramAge;
            cmd.Parameters.Add(param);
            // или
            //cmd.Parameters.Add("@p1", SqlDbType.Int).Value = paramAge;

            FillTable(cmd);
        }

        private void FillTable(SqlCommand cmd)
        {
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                table = new DataTable();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    table.Columns.Add(reader.GetName(i));
                }
                while (reader.Read())
                {
                    DataRow row = table.NewRow();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        row[i] = reader.GetValue(i);
                    }
                    table.Rows.Add(row);
                }
            }
            dataGrid.ItemsSource = table.DefaultView;
        }
    }
}
