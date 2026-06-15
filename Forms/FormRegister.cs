using System;
using System.Windows.Forms;
using BrokerApp.Scripts;
using BrokerApp.Scripts.Models;
using Npgsql;




namespace BrokerApp.Forms
{
    public partial class FormRegister: Form
    {
        private DBHelper db = new DBHelper();


        public FormRegister()
        {
            InitializeComponent();
        }

        private void registerUser(UserCreate newUser)
        {
            string query = "";

            if (comboBoxChoseRole.SelectedIndex == 0)
            {
                query = "INSERT INTO public.client (full_name, phone, email, password_hash, registration_date) VALUES (@full_name, @phone_num, @email, @password, @register_date);";
            }
            else
            {
                query = "INSERT INTO public.owner (full_name, phone, email, password_hash, registration_date) VALUES (@full_name, @phone_num, @email, @password, @register_date);";
            }

            try
            {
                db.OpenConnection();
                var sql = new NpgsqlCommand(query, db.GetConnection());
                sql.Parameters.AddWithValue("@full_name", newUser.FullName);
                sql.Parameters.AddWithValue("@phone_num", newUser.Phone);
                sql.Parameters.AddWithValue("@email", newUser.Email);
                sql.Parameters.AddWithValue("@password", newUser.Password);
                sql.Parameters.AddWithValue("@register_date", newUser.DateRegister);

                sql.ExecuteNonQuery();
            }
            catch
            {
                MessageBox.Show("Ошибка регистрации пользователя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.CloseConnection();
            }

            MessageBox.Show("Новый пользователь был зарегестрирован", "Пользователь зарегистрирован", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void buttonRegister_Click(object sender, System.EventArgs e)
        {
            if (
                textBoxFullName.Text == "" || textBoxMail.Text == "" ||
                textBoxPassword.Text == "" || textBoxPhone.Text == "" ||
                comboBoxChoseRole.SelectedIndex == -1

            )
            {
                MessageBox.Show("Заполните все строки", "Ошибка регистрации", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var user = new UserCreate();
            user.FullName = textBoxFullName.Text;
            user.Password = textBoxPassword.Text;
            user.Email = textBoxMail.Text;
            user.Phone= textBoxPassword.Text;
            
            registerUser(user);
        }
    }
}
