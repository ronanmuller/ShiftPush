using Microsoft.Extensions.DependencyInjection;
using ShiftPush;
using System.Linq;
class Program
{
    static void Main(string[] args)
    {
        // Configuração do container
        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);

        // Construção do provider
        var serviceProvider = serviceCollection.BuildServiceProvider();

        // Resolve o controller e executa
        var controller = serviceProvider.GetRequiredService<AutomationController>();
        controller.Run();
    }
    private static void ConfigureServices(IServiceCollection services)
    {
        // Registro das estratégias
        services.AddSingleton<IAutomationStrategy, WordPadSimulatorStrategy>();
        services.AddSingleton<IAutomationStrategy, MouseSimulatorStrategy>();
        services.AddSingleton<IAutomationStrategy, InputSimulatorStrategy>();

        // Registro do controller com as estratégias específicas
        services.AddSingleton<AutomationController>(provider =>
        {
            var wordPad = provider.GetServices<IAutomationStrategy>().OfType<WordPadSimulatorStrategy>().First();
            var mouse = provider.GetServices<IAutomationStrategy>().OfType<MouseSimulatorStrategy>().First();
            var input = provider.GetServices<IAutomationStrategy>().OfType<InputSimulatorStrategy>().First();

            return new AutomationController(wordPad, mouse, input);
        });
    }
}