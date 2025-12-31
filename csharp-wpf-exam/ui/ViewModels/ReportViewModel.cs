using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using Database.Entities;
using Database.Repositories;
using log4net;
using ui.Services;

namespace ui.ViewModels
{
    public class ReportViewModel : ViewModelBase
    {
        private readonly GenericRepository<CreditTransaction> _transactionRepository;
        private readonly IDialogService _dialogService;
        private readonly ILog _logger;

        private const int PageSize = 20;
        private int _currentPage = 1;
        private int _totalPages = 1;
        private DateTime _fromDate;
        private DateTime _toDate;

        private int? _userId;
        private decimal _totalWithdrawals;
        private decimal _totalDeposits;

        public ObservableCollection<CreditTransaction> Transactions { get; } = new();

        public ReportViewModel(GenericRepository<CreditTransaction> transactionRepository,
                               IDialogService dialogService,
                               ILog logger)
        {
            _transactionRepository = transactionRepository;
            _dialogService = dialogService;
            _logger = logger;

            FromDate = DateTime.Today.AddDays(-7);
            ToDate = DateTime.Today;

            LoadTransactionsCommand = new RelayCommand(LoadReport);
            NextPageCommand = new RelayCommand(NextPage, () => CurrentPage < TotalPages);
            PreviousPageCommand = new RelayCommand(PreviousPage, () => CurrentPage > 1);

            LoadReport();
        }

        public int? UserId
        {
            get => _userId;
            set { _userId = value; OnPropertyChanged(); }
        }

        public int CurrentPage
        {
            get => _currentPage;
            private set { _currentPage = value; OnPropertyChanged(); }
        }

        public int TotalPages
        {
            get => _totalPages;
            private set { _totalPages = value; OnPropertyChanged(); }
        }

        public DateTime FromDate
        {
            get => _fromDate;
            set { _fromDate = value; OnPropertyChanged(); }
        }

        public DateTime ToDate
        {
            get => _toDate;
            set { _toDate = value; OnPropertyChanged(); }
        }

        public decimal TotalWithdrawals
        {
            get => _totalWithdrawals;
            private set { _totalWithdrawals = value; OnPropertyChanged(); }
        }

        public decimal TotalDeposits
        {
            get => _totalDeposits;
            private set { _totalDeposits = value; OnPropertyChanged(); }
        }

        
        public RelayCommand LoadTransactionsCommand { get; }
        public RelayCommand NextPageCommand { get; }
        public RelayCommand PreviousPageCommand { get; }

  
        private async void LoadReport()
        {
            try
            {
                Transactions.Clear();
                _logger.Info($"Loading credit transactions. Page={CurrentPage}, From={FromDate}, To={ToDate}");

                var allTransactions = await _transactionRepository.GetAllAsync();
                var filtered = allTransactions
                    .Where(t => t.CreatedAt >= FromDate && t.CreatedAt <= ToDate);

                if (UserId.HasValue)
                    filtered = filtered.Where(t => t.UserId == UserId.Value);

                // Paginación
                var totalItems = filtered.Count();
                TotalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

                var pageData = filtered
                    .Skip((CurrentPage - 1) * PageSize)
                    .Take(PageSize)
                    .ToList();

                foreach (var t in pageData)
                    Transactions.Add(t);

                CalculateTotals(filtered);
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"An error occurred while loading the report.\n{ex.Message}");
                _logger.Error("Error loading report", ex);
            }
        }

        private void CalculateTotals(IEnumerable<CreditTransaction> transactions)
        {
            TotalWithdrawals = transactions.Where(t => t.TransactionType.Equals("Withdrawal")).Sum(t => t.Amount);
            TotalDeposits = transactions.Where(t => t.TransactionType.Equals("Deposit")).Sum(t => Math.Abs(t.Amount));
        }

        private void NextPage()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                LoadReport();
            }
        }

        private void PreviousPage()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                LoadReport();
            }
        }
    }
}
