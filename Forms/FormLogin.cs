using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BrokerApp.Scripts;
using BrokerApp.Scripts.Models;
using Npgsql;

namespace BrokerApp.Forms
{
    public partial class FormLogin : Form
    {
        private DBHelper db = new DBHelper();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void OpenForms(Form form)
        {
            Hide();
            form.Show();
        }

        private void Authorization(string password, string email)
        {
            string sql = "SELECT users.password, role.id_role FROM users" +
                " INNER JOIN public.role ON users.id_role = public.role.id_role " +
                $"WHERE users.email = @param1";

            var getedUser = new UsersGet();
            try
            {
                db.OpenConnection();
                var command = new NpgsqlCommand(sql, db.GetConnection());
                command.Parameters.AddWithValue("@param1", email);

                NpgsqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    getedUser.Password = reader.GetString(reader.GetOrdinal("password"));
                    getedUser.Role = reader.GetInt32(reader.GetOrdinal("id_role"));
                }
            }
            catch
            {
                MessageBox.Show("Такого пользователя не существует", "Ошибка в авторизации", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            finally
            {
                db.CloseConnection();
            }
            
            if (getedUser.Password != password)
            {
                MessageBox.Show("Неправильный логин или пароль", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            switch (getedUser.Role)
            {
                case 1:
                    OpenForms(new FormClient());
                    break;
                case 2:
                    OpenForms(new FormOwner());
                    break;
            }
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            var email = textBoxEmail.Text;
            var password = textBoxPassword.Text;

            if (email == "" || password == "")
            {
                MessageBox.Show("Введите данные в строки", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Authorization(password, email);
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            var formRegister = new FormRegister();
            formRegister.ShowDialog();
        }
    }
}
