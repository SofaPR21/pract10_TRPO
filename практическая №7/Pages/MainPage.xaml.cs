using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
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

namespace практическая__7
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public Doctor DoctorInfo { get; set; }
        public ObservableCollection<Patient> Patients { get; set; } = new ObservableCollection<Patient>();
        public Patient? SelectedPatient { get; set; }

        public Doctor doctorLogin = new Doctor();
        public MainPage(Doctor doctor)
        {
            InitializeComponent();
            DoctorInfo = doctor;
            DataContext = this;
            LoadPatient();
        }

        private void LoadPatient()
        {
            Patients.Clear();
            var patientFiles = Directory.GetFiles(".", "P_*.json");
            foreach (var file in patientFiles)
            {
                string jsonString = File.ReadAllText(file);
                Patient patient = JsonSerializer.Deserialize<Patient>(jsonString);
                if (patient != null)
                {
                    Patients.Add(patient);
                }
            }
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreatePatient());
            LoadPatient();
        }

        private void Reseption_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient != null)
            {
                NavigationService.Navigate(new Reception(DoctorInfo, SelectedPatient, Patients));
            }
            else
            {
                MessageBox.Show("Выберите пациента для приема!");
            }
        }

        private void Сhange_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient != null)
            {
                NavigationService.Navigate(new ChangingPatient(SelectedPatient));
            }
            else
            {
                MessageBox.Show("Выберите пациента для редактирования!");
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient != null)
            {
                bool notification = MessageBox.Show("Вы действительно хотите удалить запись?", "Внимание!", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
                if (notification)
                {
                    string filePath = $"P_{SelectedPatient.ID}.json";
                    File.Delete(filePath);
                    Patients.Remove(SelectedPatient);
                }
            }
            else
            {
                MessageBox.Show("Выберите пациента для Удаления!");
            }
        }
    }
}
