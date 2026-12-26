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
                Directory.CreateDirectory("Data");
                LoggerService logger = new LoggerService();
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
                ApplicationEventService applicationEventService =
                    new ApplicationEventService();
                ApplicationEventHandler applicationEventHandler =
                    new ApplicationEventHandler(
                        notificationService,
                        logger
                    );
                applicationEventHandler.Subscribe(
                    applicationEventService
                );
                RegisterMenu registerMenu = new RegisterMenu(
                    workerService,
                    employerService,
                    authenticationService
                );
                LoginMenu loginMenu = new LoginMenu(
                    authenticationService,
                    registerMenu
                );
                PersonService personService = new PersonService();
                AdminMenu adminMenu = new AdminMenu(
                    adminService,
                    workerService,
                    employerService,
                    personService
                );
                WorkerMenu workerMenu = new WorkerMenu(
                    workerService,
                    cvService,
                    vacancyService,
                    applicationService,
                    notificationService,
                    applicationEventService
                );
                EmployerMenu employerMenu = new EmployerMenu(
                    employerService,
                    vacancyService,
                    applicationService,
                    notificationService,
                    cvService,
                    workerService
                );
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
