using System.Windows;

namespace Practica6
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем введённые данные
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            // Проверка на пустые поля
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Пожалуйста, введите логин!",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                LoginTextBox.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите пароль!",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                PasswordBox.Focus();
                return;
            }

            // Если всё заполнено — показываем сообщение об успехе
            MessageBox.Show($"Добро пожаловать, {login}!\nРегистрация прошла успешно.",
                            "Успех",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
        }
    }
}