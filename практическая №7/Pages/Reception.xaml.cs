using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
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
using практическая__7.Class;

namespace практическая__7
{
    /// <summary>
    /// Логика взаимодействия для Reception.xaml
    /// </summary>
    public partial class Reception : Page
    {
        public Doctor doctor { get; set; }
        public Patient patient { get; set; }
        public ObservableCollection<Patient> allPatients { get; set; }
        public AppointmentStories newAppointmentStories { get; set; } = new AppointmentStories();
        public Patient? SelectedPatient { get; set; }

        public Reception(Doctor DoctorInfo, Patient SelectedPacient, ObservableCollection<Patient> patients)
        {
            InitializeComponent();
            patient = SelectedPacient;
            doctor = DoctorInfo;
            allPatients = patients;
            newAppointmentStories.Date = DateTime.Now.ToString();
            AgeTextBox.Text = " " + ControlComingOfAge(patient.Birthday);

            //string historyInfo = $"История пациента {patient.Name}:\n";
            //if (patient.AppointmentStories != null)
            //{
            //    foreach (var story in patient.AppointmentStories)
            //    {
            //        historyInfo += $"- Date: '{story.Date}'\n";
            //    }
            //}
            //MessageBox.Show(historyInfo, "Отладка истории");

            LastPriem.Text = LastReception(null);
            DataContext = this;
        }

        public string ControlComingOfAge(DateTime patient)
        {
            DateTime today = DateTime.Today;

            int age = (today.Year - patient.Year);

            if (today.Month < patient.Month || (today.Month == patient.Month && today.Day < patient.Day))
            {
                age--;
            }

            if (age >= 18)
            {
                return $"{age} (Совершеннолетний)";
            }
            else
            {
                return $"{age} (Не совершеннолетний)";
            }
        }

        public string LastReception(DateTime? LastDatePriem)
        {
            if (patient.AppointmentStories == null || patient.AppointmentStories.Count == 0)
            {
                return "Первый прием в клинике";
            }

            DateTime lastDate = DateTime.MinValue;
            bool foundAny = false;

            foreach (var story in patient.AppointmentStories)
            {
               
                DateTime storyDate = story.LastAppointment;

                if (!foundAny || storyDate > lastDate)
                {
                    lastDate = storyDate;
                    foundAny = true;
                }
            }

            if (!foundAny)
            {
                return "Первый прием в клинике";
            }

            int days = (DateTime.Today - lastDate.Date).Days;

            if (days < 0)
            {
                return "Дата в будущем (ошибка)";
            }

            return $"{days} дней назад";
        }

        private void Change_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ChangingPatient(SelectedPatient));
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            patient.AppointmentStories.Add(new AppointmentStories
            {
                Date = newAppointmentStories.Date,
                LastAppointment = newAppointmentStories.LastAppointment,
                LastDoctor = doctor.ID,
                Diagnosis = newAppointmentStories.Diagnosis,
                Recomendations = newAppointmentStories.Recomendations
            });

            var options = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
                WriteIndented = true
            };
            string fileName = $"P_{patient.ID}.json";
            patient.Diagnosis = newAppointmentStories.Diagnosis;

            string jsonString = JsonSerializer.Serialize(patient, options);
            File.WriteAllText(fileName, jsonString);

            var index = allPatients.IndexOf(patient);
            if (index >= 0)
            {
                allPatients[index] = patient;
            }

            newAppointmentStories = new AppointmentStories
            {
                LastDoctor = doctor.ID
            };
            OnPropertyChanged(nameof(newAppointmentStories));

            MessageBox.Show("Прием успешно сохранен!");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

