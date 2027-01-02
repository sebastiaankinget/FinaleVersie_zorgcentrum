using helloWP.ViewModels;
using System.Windows;
using ZorgcentrumWpf;



namespace helloWP
{
    public partial class App : Application
    {

        /*public App()
        {
            IServiceCollection services = new ServiceCollection();
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>();
            services.AddSingleton<MaakAfspraakViewModel>();
            services.AddSingleton<AdminViewModel>();
            services.AddSingleton<ReadOnlyViewModel>();


            _serviceProvider = services.BuildServiceProvider();
        }


        protected override void xOnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
        */
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // toDo:
            //MainWindow wnd = new MainWindow();
            if (e.Args.Length == 1)
                MessageBox.Show("Now opening file: \n\n" + e.Args[0]);
            //wnd.Show();
        }
    }
}