using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Database.Entities;
using Database.Repositories;
using ui.Services;

namespace ui.ViewModels
{
    public class ReportViewModel : ViewModelBase
    {
        private readonly GenericRepository<CreditTransaction> _transactionRepository;
        private readonly IDialogService _dialogService;

        public ReportViewModel(
            GenericRepository<CreditTransaction> transactionRepository,
            IDialogService dialogService)
        {
            _transactionRepository = transactionRepository;
            _dialogService = dialogService;

            FromDate = DateTime.Today.AddDays(-7);
            ToDate = DateTime.Today;
            Transactions = new ObservableCollection<CreditTransaction>();
            LoadReport();
        }

        // -----------------------------
        // Filters
        // -----------------------------

        private int? _userId;
        public int? UserId
        {
            get => _userId;
            set
            {
                _userId = value;
                OnPropertyChanged();
            }
        }

        private DateTime _fromDate;
        public DateTime FromDate
        {
            get => _fromDate;
            set
            {
                _fromDate = value;
                OnPropertyChanged();
            }
        }

        private DateTime _toDate;
        public DateTime ToDate
        {
            get => _toDate;
            set
            {
                _toDate = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<CreditTransaction> Transactions { get; }

        private decimal _totalCredits;
        public decimal TotalCredits
        {
            get => _totalCredits;
            private set
            {
                _totalCredits = value;
                OnPropertyChanged();
            }
        }

        private decimal _totalDebits;
        public decimal TotalDebits
        {
            get => _totalDebits;
            private set
            {
                _totalDebits = value;
                OnPropertyChanged();
            }
        }


        public RelayCommand LoadTransactionsCommand => new RelayCommand(() =>
        {
            LoadReport();
        });

        private async void LoadReport()
        {
            try
            {
                Transactions.Clear();

                var transactions = await _transactionRepository.GetAllAsync();
                var query = transactions.Where(t => t.CreatedAt >= FromDate &&
                                               t.CreatedAt <= ToDate);

                if (UserId.HasValue)
                    query = query.Where(t => t.UserId == UserId.Value);

                var result = query.ToList();

                foreach (var transaction in result)
                    Transactions.Add(transaction);

                CalculateTotals(result);
            }
            catch (Exception ex)
            {
                _dialogService.ShowError(
                    "An error occurred while loading the report.\n" + ex.Message);
            }
        }

        private void CalculateTotals(IEnumerable<CreditTransaction> transactions)
        {
            TotalCredits = transactions
                .Where(t => t.Amount > 0)
                .Sum(t => t.Amount);

            TotalDebits = transactions
                .Where(t => t.Amount < 0)
                .Sum(t => Math.Abs(t.Amount));
        }
    }
}
