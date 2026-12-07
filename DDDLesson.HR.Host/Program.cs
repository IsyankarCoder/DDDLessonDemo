using DDDLesson.HR.Host.Handlers;
using Microsoft.Extensions.DependencyInjection;
using MediatR;
using DDDLesson.HR.Host.Services; 
using DDDLesson.HR.Domain.Employee;
using DDDLesson.HR.Domain.Common;

namespace DDDLesson.HR.Host
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var services = new ServiceCollection();

            services.AddLogging();
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(SendWelcomeEmailHandler).Assembly));
            services.AddScoped<IEmailService, FakeEmailService>();


            var serviceProvider = services.BuildServiceProvider();
            var mediator = serviceProvider.GetRequiredService<IMediator>();


            //Employee create

            var employee = Employee.Create(Guid.NewGuid(),
                                           new FirstName("Volkan"),
                                           new LastName("Genç"),
                                           new EmailAddress("a@b.com"),
                                           new PhoneNumber("123456"),
                                           new DateTime(1980, 4, 7),
                                           DateTime.UtcNow,
                                           new Salary(50000, "USD"),
                                           EmployeeRole.Developer,
                                           EducationLevel.Master);

            foreach (var domainEvent in employee.GetDomainEvents())
            {
                 
                await mediator.Publish(domainEvent);
            }


            Console.ReadLine();
        }
    }
}
