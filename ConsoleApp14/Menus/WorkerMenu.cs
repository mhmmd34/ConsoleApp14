using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14.Menus
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    namespace ConsoleApp14.WorkerMenu
    {
        public class WorkerMenu
        {
            private WorkerService _workerService;
            private CVService _cvService;
            private VacancyService _vacancyService;
            private ApplicationService _applicationService;
            private NotificationService _notificationService;
            private ApplicationEventService _applicationEventService;

            public WorkerMenu(
                WorkerService workerService,
                CVService cvService,
                VacancyService vacancyService,
                ApplicationService applicationService,
                NotificationService notificationService,
                ApplicationEventService applicationEventService)
            {
                _workerService = workerService;
                _cvService = cvService;
                _vacancyService = vacancyService;
                _applicationService = applicationService;
                _notificationService = notificationService;
                _applicationEventService = applicationEventService;
            }

            public void Show(Worker worker)
            {
                while (true)
                {
                    Console.Clear();

                    Console.WriteLine("==============================");
                    Console.WriteLine("          WORKER PANEL");
                    Console.WriteLine("==============================");
                    Console.WriteLine("1. Melumatlarima bax");
                    Console.WriteLine("2. CV-lerimi goster");
                    Console.WriteLine("3. Vakansiyalara bax");
                    Console.WriteLine("4. Vakansiyaya muraciet et");
                    Console.WriteLine("5. Muracietlerimi goster");
                    Console.WriteLine("6. Bildirislerim");
                    Console.WriteLine("0. Logout");
                    Console.WriteLine("==============================");

                    int choice = ConsoleHelper.ReadInt("Seciminiz: ");

                    if (choice == 0)
                    {
                        return;
                    }

                    try
                    {
                        if (choice == 1)
                        {
                            ShowMyInformation(worker);
                        }
                        else if (choice == 2)
                        {
                            ShowMyCVs(worker);
                        }
                        else if (choice == 3)
                        {
                            ShowVacancies();
                        }
                        else if (choice == 4)
                        {
                            ApplyForVacancy(worker);
                        }
                        else if (choice == 5)
                        {
                            ShowMyApplications(worker);
                        }
                        else if (choice == 6)
                        {
                            ShowNotifications(worker);
                        }
                        else
                        {
                            Console.WriteLine("Yanlis secim!");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Xeta: " + ex.Message);
                    }

                    ConsoleHelper.PressEnter();
                }
            }

            private void ShowMyInformation(Worker worker)
            {
                Console.Clear();

                worker.ShowInformation();

                ConsoleHelper.PressEnter();
            }

            private void ShowMyCVs(Worker worker)
            {
                Console.Clear();

                List<CV> cvs = _cvService.GetByWorker(worker.Id);

                if (cvs.Count == 0)
                {
                    Console.WriteLine("Sizin CV-niz yoxdur.");
                    return;
                }

                foreach (CV cv in cvs)
                {
                    Console.WriteLine("------------------------------");
                    Console.WriteLine("CV ID: " + cv.Id);
                    Console.WriteLine("Ixtisas: " + cv.Specialty);
                    Console.WriteLine("Tehsil: " + cv.School);
                    Console.WriteLine("Qebul bali: " +
                        cv.UniversityAdmissionScore);
                }
            }

            private void ShowVacancies()
            {
                Console.Clear();

                List<Vacancy> vacancies =
                    _vacancyService.GetActiveVacancies();

                if (vacancies.Count == 0)
                {
                    Console.WriteLine("Aktiv vakansiya yoxdur.");
                    return;
                }

                foreach (Vacancy vacancy in vacancies)
                {
                    Console.WriteLine("------------------------------");
                    Console.WriteLine("ID: " + vacancy.Id);
                    Console.WriteLine("Ad: " + vacancy.Title);
                    Console.WriteLine("Ixtisas: " + vacancy.Specialty);
                    Console.WriteLine("Seher: " + vacancy.City);
                    Console.WriteLine("Maas: " + vacancy.Salary);
                    Console.WriteLine("Teleb olunan tecrube: " +
                        vacancy.RequiredExperience);
                    Console.WriteLine("Son tarix: " + vacancy.Deadline);
                }
            }

            private void ApplyForVacancy(Worker worker)
            {
                Console.Clear();

                Guid vacancyId =
                    ConsoleHelper.ReadGuid("Vakansiya ID: ");

                Vacancy vacancy = _vacancyService.GetById(vacancyId);

                if (vacancy == null)
                {
                    Console.WriteLine("Vakansiya tapilmadi!");
                    return;
                }

                if (!vacancy.IsActive || vacancy.Deadline < DateTime.Now)
                {
                    Console.WriteLine("Bu vakansiya aktiv deyil!");
                    return;
                }

                List<CV> cvs = _cvService.GetByWorker(worker.Id);

                if (cvs.Count == 0)
                {
                    Console.WriteLine("Evvelce CV yaratmalisiniz!");
                    return;
                }

                Console.WriteLine("CV-leriniz:");

                foreach (CV cv in cvs)
                {
                    Console.WriteLine(cv.Id + " - " + cv.Specialty);
                }

                Guid cvId = ConsoleHelper.ReadGuid("CV ID secin: ");

                CV selectedCV = cvs.FirstOrDefault(x => x.Id == cvId);

                if (selectedCV == null)
                {
                    Console.WriteLine("Secdiyiniz CV size aid deyil!");
                    return;
                }

                Application application = new Application();

                application.WorkerId = worker.Id;
                application.EmployerId = vacancy.EmployerId;
                application.VacancyId = vacancy.Id;
                application.CVId = selectedCV.Id;

                _applicationService.Add(application);
                _applicationEventService.OnApplicationCreated(application);

                Console.WriteLine("Muracietiniz ugurla gonderildi!");
            }

            private void ShowMyApplications(Worker worker)
            {
                Console.Clear();

                List<Application> applications =
                    _applicationService.GetByWorker(worker.Id);

                if (applications.Count == 0)
                {
                    Console.WriteLine("Muracietiniz yoxdur.");
                    return;
                }

                foreach (Application application in applications)
                {
                    Console.WriteLine("------------------------------");
                    Console.WriteLine("Muraciet ID: " + application.Id);
                    Console.WriteLine("Vakansiya ID: " + application.VacancyId);
                    Console.WriteLine("Tarix: " + application.ApplicationDate);
                    Console.WriteLine("Status: " + application.Status);
                }
            }

            private void ShowNotifications(Worker worker)
            {
                Console.Clear();

                List<Notification> notifications =
                    _notificationService.GetNotifications(worker.Id);

                if (notifications.Count == 0)
                {
                    Console.WriteLine("Bildirisiniz yoxdur.");
                    return;
                }

                foreach (Notification notification in notifications)
                {
                    Console.WriteLine("------------------------------");
                    Console.WriteLine("ID: " + notification.Id);
                    Console.WriteLine("Mesaj: " + notification.Message);
                    Console.WriteLine("Tarix: " + notification.CreatedDate);

                    Console.WriteLine("Status: " +
                        (notification.IsRead ? "Oxunub" : "Oxunmayib"));

                    if (!notification.IsRead)
                    {
                        _notificationService.MarkAsRead(notification.Id);
                    }
                }
            }
        }
    }

    }
