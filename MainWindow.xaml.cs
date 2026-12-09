using System.Collections.Generic;
using System.Windows;
using практика24.models;
using практика24.models;

namespace практика24
{
    public partial class MainWindow : Window
    {
        List<Account> accounts = new List<Account>();

        public MainWindow()
        {
            InitializeComponent();

            accounts.Add(new Client("client", "123", "Даша"));

            accounts.Add(new Employee("employee", "123", "Александр",
                new Department("Абонемент")));
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Password;

            foreach (Account account in accounts)
            {
                if (account.Login == login && account.Password == password)
                {
                    if (account is Client)
                    {
                        ClientWindow window = new ClientWindow();
                        window.Show();
                        this.Close();
                    }
                    else if (account is Employee)
                    {
                        EmployeeWindow window = new EmployeeWindow();
                        window.Show();
                        this.Close();
                    }

                    return;
                }
            }

            MessageBox.Show("Неверный логин или пароль!");
        }
    }
}

