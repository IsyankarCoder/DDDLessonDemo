using DDDLesson.HR.Host.Handlers;
using Microsoft.Extensions.DependencyInjection;
using MediatR;
using DDDLesson.HR.Host.Services; 
using DDDLesson.HR.Domain.Employee;
using DDDLesson.HR.Domain.Common;
using DDDLesson.HR.Domain.Employee.Services;

namespace DDDLesson.HR.Host
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var services = new ServiceCollection();

            services.AddLogging();
            services.AddScoped<IBaseSalaryCalculator, BaseSalaryCalculator>();
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(SendWelcomeEmailHandler).Assembly));
            services.AddScoped<IEmailService, FakeEmailService>();
            
           

            var serviceProvider = services.BuildServiceProvider();
            var mediator = serviceProvider.GetRequiredService<IMediator>();
            var serviceCalculator = serviceProvider.GetRequiredService<IBaseSalaryCalculator>();
            var educationLevel = EducationLevel.Master;


            //Employee create

            var employee = Employee.Create(Guid.NewGuid(),
                                           new FirstName("Volkan"),
                                           new LastName("Genç"),
                                           new EmailAddress("a@b.com"),
                                           new PhoneNumber("123456"),
                                           new DateTime(1980, 4, 7),
                                           DateTime.UtcNow,
                                           EmployeeRole.Developer,
                                           EducationLevel.Master,
                                           serviceCalculator);

            foreach (var domainEvent in employee.GetDomainEvents())
            {
                 
                await mediator.Publish(domainEvent);
            }


            Console.ReadLine();
        }
    }
}
