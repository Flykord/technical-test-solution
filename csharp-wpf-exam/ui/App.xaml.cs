using System;
using System.IO;
using System.Reflection;
using System.Windows;
using Database;
using Database.Entities;
using Database.Repositories;
using log4net;
using log4net.Config;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ui.Services;
using ui.ViewModels;

namespace ui
{
    public partial class App : Application
    {
        private ServiceProvider _serviceProvider;
        private GenericRepository<User> _userRepository;
        private GenericRepository<CreditTransaction> _creditTransactionRepository;

        /// <summary>
        /// Set base configuration settings and default view models attribute injection
        /// </summary>
        /// <param name="e"></param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var configuration = new ConfigurationBuilder()
                                    .SetBasePath(AppContext.BaseDirectory)
                                    .AddJsonFile("appsettings.json", optional: false)
                                    .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));

            ILog logger = LogManager.GetLogger(typeof(App));
            _userRepository = new GenericRepository<User>(new AppDbContext(options));
            _creditTransactionRepository = new GenericRepository<CreditTransaction>(new AppDbContext(options));
            IDialogService dialogService = new DialogService();
            var userViewModel = new UserViewModel(_userRepository, dialogService,logger);
            var reportViewModel = new ReportViewModel(_creditTransactionRepository,dialogService,logger);
            var mainVm = new MainWindowViewModel(
                userViewModel,
                reportViewModel,
                dialogService
            );

            var window = new MainWindow
            {
                DataContext = mainVm
            };

            window.Show();
        }

    }
}
