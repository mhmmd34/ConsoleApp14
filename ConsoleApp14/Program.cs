using ConsoleApp14.Menus;
using ConsoleApp14.Menus.ConsoleApp14.WorkerMenu;

namespace ConsoleApp14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // 1. Data qovluğunu yarat
                Directory.CreateDirectory("Data");

                // 2. Logger yarat
                LoggerService logger = new LoggerService();

                // 3. Bütün Service-ləri yarat
                WorkerService workerService =
                    new WorkerService(logger);

                EmployerService employerService =
                    new EmployerService(logger);

                VacancyService vacancyService =
                    new VacancyService(logger);

                CVService cvService =
                    new CVService(logger);

                ApplicationService applicationService =
                    new ApplicationService(logger);

                NotificationService notificationService =
                    new NotificationService(logger);

                AdminService adminService =
                    new AdminService(logger);

                AuthenticationService authenticationService =
                    new AuthenticationService(logger);

                // 4. Event sistemini yarat
                ApplicationEventService applicationEventService =
                    new ApplicationEventService();

                ApplicationEventHandler applicationEventHandler =
                    new ApplicationEventHandler(
                        notificationService,
                        logger
                    );

                // Event-ə abunə olmaq
                applicationEventHandler.Subscribe(
                    applicationEventService
                );

                // 5. RegisterMenu yarat
                RegisterMenu registerMenu = new RegisterMenu(
                    workerService,
                    employerService,
                    authenticationService
                );

                // 6. LoginMenu yarat
                LoginMenu loginMenu = new LoginMenu(
                    authenticationService,
                    registerMenu
                );

                // 7. PersonService yarat
                PersonService personService = new PersonService();

                // 8. AdminMenu yarat
                AdminMenu adminMenu = new AdminMenu(
                    adminService,
                    workerService,
                    employerService,
                    personService
                );

                // 9. WorkerMenu yarat
                WorkerMenu workerMenu = new WorkerMenu(
                    workerService,
                    cvService,
                    vacancyService,
                    applicationService,
                    notificationService,
                    applicationEventService
                );

                // 10. EmployerMenu yarat
                EmployerMenu employerMenu = new EmployerMenu(
                    employerService,
                    vacancyService,
                    applicationService,
                    notificationService,
                    cvService,
                    workerService
                );

                // 11. Əsas proqram dövrü
                bool isRunning = true;

                while (isRunning)
                {
                    Console.Clear();

                    User user = loginMenu.Show();

                    if (user == null)
                    {
                        isRunning = false;
                    }
                    else if (user.Role == "Worker")
                    {
                        Worker worker = workerService.GetById(
                            user.PersonId
                        );

                        workerMenu.Show(worker);
                    }
                    else if (user.Role == "Employer")
                    {
                        Employer employer = employerService.GetById(
                            user.PersonId
                        );

                        employerMenu.Show(employer);
                    }
                    else if (user.Role == "Admin")
                    {
                        adminMenu.Show();
                    }
                    else
                    {
                        Console.WriteLine("Taninmayan istifadeci rolu!");
                        Console.ReadKey();
                    }
                }

                Console.WriteLine("Proqram baglandi.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Sistem xetasi: " + ex.Message
                );

                Console.WriteLine(
                    "Proqrami yeniden ise salin."
                );

                Console.ReadKey();
            }
        }
    }
}
