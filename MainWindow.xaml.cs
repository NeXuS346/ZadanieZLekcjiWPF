using System.Collections.ObjectModel;
using System.Windows;

namespace ToDoAppFK
{
    
    public partial class MainWindow : Window
    {
        ObservableCollection<ToDoTask> list = new ObservableCollection<ToDoTask>();
        public MainWindow()
        {
            InitializeComponent();
            Lista.ItemsSource = list;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                
                ToDoTask task = new ToDoTask(
                    entryTytul.Text,
                    DatePickerX.SelectedDate
                );

                list.Add(task);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}