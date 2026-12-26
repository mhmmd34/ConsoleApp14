using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14.Menus
{
    public class EmployerMenu
    {
        private EmployerService _employerService;
        private VacancyService _vacancyService;
        private ApplicationService _applicationService;
        private NotificationService _notificationService;
        private CVService _cvService;
        private WorkerService _workerService;
        public EmployerMenu(
            EmployerService employerService,
            VacancyService vacancyService,
            ApplicationService applicationService,
            NotificationService notificationService,
            CVService cvService,
            WorkerService workerService)
        {
            _employerService = employerService;
            _vacancyService = vacancyService;
            _applicationService = applicationService;
            _notificationService = notificationService;
            _cvService = cvService;
            _workerService = workerService;
        }
        public void Show(Employer employer)
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("===== ISHE GOTUREN PANELI =====");
                Console.WriteLine("1. Melumatlarimi goster");
                Console.WriteLine("2. Vakansiyalarimi goster");
                Console.WriteLine("3. Yeni vakansiya elave et");
                Console.WriteLine("4. Vakansiyani yenile");
                Console.WriteLine("5. Vakansiyani sil");
                Console.WriteLine("6. Müracietlere bax");
                Console.WriteLine("7. Müracietin statusunu deyis");
                Console.WriteLine("8. Bildirisler");
                Console.WriteLine("0. Cixis");
                int choice = ConsoleHelper.ReadInt("Seciminiz: ");
                if (choice == 1)
                {
                    ShowMyInformation(employer);
                }
                else if (choice == 2)
                {
                    ShowMyVacancies(employer);
                }
                else if (choice == 3)
                {
                    AddVacancy(employer);
                }
                else if (choice == 4)
                {
                    UpdateVacancy(employer);
                }
                else if (choice == 5)
                {
                    DeleteVacancy(employer);
                }
                else if (choice == 6)
                {
                    ShowApplications(employer);
                }
                else if (choice == 7)
                {
                    ChangeApplicationStatus(employer);
                }
                else if (choice == 8)
                {
                    ShowNotifications(employer);
                }
                else if (choice == 0)
                {
                    isRunning = false;
                }
                else
                {
                    Console.WriteLine("Yanlis secim!");
                    ConsoleHelper.PressEnter();
                }
            }
        }
        private void ShowMyInformation(Employer employer)
        {
            Console.Clear();
            employer.ShowInformation();
            ConsoleHelper.PressEnter();
        }
        private void ShowMyVacancies(Employer employer)
        {
            Console.Clear();
            List<Vacancy> vacancies = _vacancyService.GetAll()
                .Where(x => x.EmployerId == employer.Id)
                .ToList();
            Console.WriteLine("===== MENIM VAKANSIYALARIM =====");
            if (vacancies.Count == 0)
            {
                Console.WriteLine("Sizin hele vakansiyaniz yoxdur.");
            }
            else
            {
                foreach (Vacancy vacancy in vacancies)
                {
                    Console.WriteLine("-------------------------");
                    Console.WriteLine("ID: " + vacancy.Id);
                    Console.WriteLine("Basliq: " + vacancy.Title);
                    Console.WriteLine("Ixtisas: " + vacancy.Specialty);
                    Console.WriteLine("Maas: " + vacancy.Salary);
                    Console.WriteLine("Seher: " + vacancy.City);
                    Console.WriteLine("Tecrube: " + vacancy.RequiredExperience);
                    Console.WriteLine("Son tarix: " + vacancy.Deadline);
                    Console.WriteLine("Aktivdir: " + vacancy.IsActive);
                }
            }

            ConsoleHelper.PressEnter();
        }

        private void AddVacancy(Employer employer)
        {
            Console.Clear();
            try
            {
                Vacancy vacancy = new Vacancy();
                vacancy.Title = ConsoleHelper.ReadString("Vakansiya adi: ");
                vacancy.Description = ConsoleHelper.ReadString("Aciqlama: ");
                vacancy.Specialty = ConsoleHelper.ReadString("Ixtisas: ");
                vacancy.Salary = ConsoleHelper.ReadDouble("Maas: ");
                vacancy.City = ConsoleHelper.ReadString("Seher: ");
                vacancy.RequiredExperience = ConsoleHelper.ReadInt("Teleb olunan tecrube (il): ");
                string skills = ConsoleHelper.ReadString(
                    "Teleb olunan bacariqlar (vergulle ayirin): ");
                string[] skillArray = skills.Split(',');
                foreach (string skill in skillArray)
                {
                    if (!string.IsNullOrWhiteSpace(skill))
                    {
                        vacancy.RequiredSkills.Add(skill.Trim());
                    }
                }
                Console.WriteLine("Son tarixi daxil edin:");
                int year = ConsoleHelper.ReadInt("Il: ");
                int month = ConsoleHelper.ReadInt("Ay: ");
                int day = ConsoleHelper.ReadInt("Gun: ");
                vacancy.Deadline = new DateTime(year, month, day);
                vacancy.EmployerId = employer.Id;
                vacancy.IsActive = true;
                _vacancyService.Add(vacancy);
                Console.WriteLine("Vakansiya ugurla elave edildi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xeta: " + ex.Message);
            }
            ConsoleHelper.PressEnter();
        }

        private void UpdateVacancy(Employer employer)
        {
            Console.Clear();
            try
            {
                Guid id = ConsoleHelper.ReadGuid("Yenilemek istediyiniz vakansiyanin ID-si: ");
                Vacancy vacancy = _vacancyService.GetById(id);
                if (vacancy == null || vacancy.EmployerId != employer.Id)
                {
                    Console.WriteLine("Vakansiya tapilmadi!");
                }
                else
                {
                    Console.WriteLine("Yeni melumatlari daxil edin:");
                    vacancy.Title = ConsoleHelper.ReadString("Yeni ad: ");
                    vacancy.Description = ConsoleHelper.ReadString("Yeni aciqlama: ");
                    vacancy.Specialty = ConsoleHelper.ReadString("Yeni ixtisas: ");
                    vacancy.Salary = ConsoleHelper.ReadDouble("Yeni maas: ");
                    vacancy.City = ConsoleHelper.ReadString("Yeni seher: ");
                    vacancy.RequiredExperience = ConsoleHelper.ReadInt("Yeni tecrube telebi: ");
                    _vacancyService.Update(vacancy);
                    Console.WriteLine("Vakansiya yenilendi!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xeta: " + ex.Message);
            }
            ConsoleHelper.PressEnter();
        }
        private void DeleteVacancy(Employer employer)
        {
            Console.Clear();
            try
            {
                Guid id = ConsoleHelper.ReadGuid("Silmek istediyiniz vakansiyanin ID-si: ");
                Vacancy vacancy = _vacancyService.GetById(id);
                if (vacancy == null || vacancy.EmployerId != employer.Id)
                {
                    Console.WriteLine("Vakansiya tapilmadi!");
                }
                else
                {
                    _vacancyService.Delete(id);
                    Console.WriteLine("Vakansiya silindi!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xeta: " + ex.Message);
            }
            ConsoleHelper.PressEnter();
        }
        private void ShowApplications(Employer employer)
        {
            Console.Clear();
            List<Application> applications =
                _applicationService.GetByEmployer(employer.Id);
            Console.WriteLine("===== GELEN MURACIETLER =====");
            if (applications.Count == 0)
            {
                Console.WriteLine("Hele muraciet yoxdur.");
            }
            else
            {
                foreach (Application application in applications)
                {
                    Worker worker = _workerService.GetById(application.WorkerId);
                    Console.WriteLine("-------------------------");
                    Console.WriteLine("Muraciet ID: " + application.Id);
                    Console.WriteLine("Vakansiya ID: " + application.VacancyId);
                    Console.WriteLine("Ise muraciet eden: " +
                        (worker == null ? "Tapilmadi" : worker.Name + " " + worker.Surname));
                    Console.WriteLine("Status: " + application.Status);
                    Console.WriteLine("Tarix: " + application.ApplicationDate);
                    CV cv = _cvService.GetById(application.CVId);
                    if (cv != null)
                    {
                        Console.WriteLine("CV ixtisasi: " + cv.Specialty);
                        Console.WriteLine("Tehsil: " + cv.School);
                        Console.WriteLine("Universitet bali: " + cv.UniversityAdmissionScore);
                        Console.WriteLine("GitHub: " + cv.GitHubLink);
                        Console.WriteLine("LinkedIn: " + cv.LinkedInLink);
                    }
                }
            }
            ConsoleHelper.PressEnter();
        }

        private void ChangeApplicationStatus(Employer employer)
        {
            Console.Clear();
            try
            {
                Guid id = ConsoleHelper.ReadGuid("Muraciet ID-si: ");
                List<Application> applications =
                    _applicationService.GetByEmployer(employer.Id);
                Application application = applications.FirstOrDefault(x => x.Id == id);
                if (application == null)
                {
                    Console.WriteLine("Muraciet tapilmadi!");
                }
                else
                {
                    Console.WriteLine("1. Qebul edildi");
                    Console.WriteLine("2. Imtina edildi");
                    int choice = ConsoleHelper.ReadInt("Seciminiz: ");
                    if (choice == 1)
                    {
                        _applicationService.ChangeStatus(id, "Accepted");
                        _notificationService.SendNotification(
                            application.WorkerId,
                            "Vakansiya muracietiniz qebul edildi.");
                        Console.WriteLine("Muraciet qebul edildi!");
                    }
                    else if (choice == 2)
                    {
                        _applicationService.ChangeStatus(id, "Rejected");
                        _notificationService.SendNotification(
                            application.WorkerId,
                            "Vakansiya muracietiniz redd edildi.");
                        Console.WriteLine("Muraciet redd edildi!");
                    }
                    else
                    {
                        Console.WriteLine("Yanlis secim!");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xeta: " + ex.Message);
            }

            ConsoleHelper.PressEnter();
        }
        private void ShowNotifications(Employer employer)
        {
            Console.Clear();
            List<Notification> notifications =
                _notificationService.GetNotifications(employer.Id);
            Console.WriteLine("===== BILDIRISLER =====");
            if (notifications.Count == 0)
            {
                Console.WriteLine("Bildiris yoxdur.");
            }
            else
            {
                foreach (Notification notification in notifications)
                {
                    Console.WriteLine("-------------------------");
                    Console.WriteLine("Mesaj: " + notification.Message);
                    Console.WriteLine("Tarix: " + notification.CreatedDate);
                    Console.WriteLine("Oxunub: " + notification.IsRead);
                    if (!notification.IsRead)
                    {
                        _notificationService.MarkAsRead(notification.Id);
                    }
                }
            }
            ConsoleHelper.PressEnter();
        }
    }
}
