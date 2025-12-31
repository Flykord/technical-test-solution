using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Database.Entities;
using Database.Repositories;
using log4net;
using ui.Services;

namespace ui.ViewModels
{
    public class UserViewModel : ViewModelBase
    {
        private string _username,
                       _cardNumber = string.Empty;
        private readonly GenericRepository<User> _userRepository;
        private readonly IDialogService _dialogService;
        private readonly ILog _logger;
        private bool _isActive;
        public ObservableCollection<User> Users { get; set; } = new ObservableCollection<User>();
        public User _selectedUser;
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
            }
        }

        public string CardNumber
        {
            get => _cardNumber;
            set
            {
                _cardNumber = value; 
                OnPropertyChanged(nameof(CardNumber));
            }
        }

        public bool IsActive
        {
            get => _isActive;
            set
            {
                _isActive = value;
                OnPropertyChanged(nameof(IsActive));
            }
        }

        public User SelectedUser
        {
            get => _selectedUser; 
            set
            {
                _selectedUser = value;
                OnPropertyChanged(nameof(SelectedUser));
                ShowSelectedUser();
            }
        }

        public UserViewModel(GenericRepository<User> userRepository,
                             IDialogService dialogService,
                             ILog logger)
        {
            _userRepository = userRepository;
            _dialogService = dialogService;
            _logger = logger;
            LoadUsers();
        }
        public RelayCommand AddUserCommand => new RelayCommand(() =>
        {
            AddUser();
        });
        public RelayCommand UpdateUserCommand => new RelayCommand(() =>
        {
            UpdateUser();
        });
        public RelayCommand DeleteUserCommand => new RelayCommand(() =>
        {
            DeleteUser();
        });

        private async void LoadUsers()
        {
            try
            {
                var users = await _userRepository.GetAllAsync();
                Users = new ObservableCollection<User>(users);
            }
            catch (Exception ex)
            {
                _logger.Error("Error loading users", ex);
            }
        }
        private bool CanAddUser()
        {
            return (!string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(CardNumber));
        }

        private async void AddUser()
        {
            try
            {
                await AddUserAsync();
            }
            catch (Exception ex)
            {
                _logger.Error("Error adding user", ex);
                _dialogService.ShowError("An error occurred while adding the user.");
            }
        }
        private async Task AddUserAsync()
        {
            if (!CanAddUser())
            {
                _dialogService.ShowError("Username and Card Number are required.");
                return;
            }
            var newUser = new User
            {
                Fullname = this.Username,
                CardNumber = this.CardNumber,
                CreatedAt = DateTime.Now,
                IsActive = this.IsActive
            };

            await _userRepository.AddAsync(newUser);
            Users.Add(newUser);

            _logger.Info($"Added user: {Username}");
            ClearFields();
        }

        private async void DeleteUser()
        {
            try
            {
                await DeleteUserAsync();
            }catch(Exception ex)
            {
                _logger.Error("Error deleting user", ex);
                _dialogService.ShowError("An error occurred while adding the user.");
            }
        }

        private async Task DeleteUserAsync()
        {
            if (SelectedUser == null)
                return;

            if (!ConfirmDelete())
                return;

            try
            {
                await _userRepository.DeleteAsync(SelectedUser);

                Users.Remove(SelectedUser);
                _logger.Info($"User deleted: {Username}");
                SelectedUser = null;
                ClearFields();
            }
            catch (Exception ex)
            {
                _logger.Error("Error deleting user", ex);
                ShowError("Could not delete user");
            }
        }

        private async void UpdateUser()
        {
            try
            {
                await UpdateUserAsync();
                _logger.Info($"Updated user: {SelectedUser.Fullname}");
                SelectedUser = null;
                ClearFields();
            }catch(Exception ex)
            {
                _logger.Error("Error deleting user", ex);
                ShowError("Could not delete user");
            }
        }
        private async Task UpdateUserAsync()
        {
            if (SelectedUser == null)
                return;

            if (!ValidateUser(SelectedUser))
                return;

            try
            {
                await _userRepository.UpdateAsync(SelectedUser);
                _logger.Info($"User updated: {SelectedUser.Fullname}");
            }
            catch (Exception ex)
            {
                _logger.Error("Error updating user", ex);
                ShowError("Could not update user");
            }
        }

        private bool ValidateUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Fullname)
                && string.IsNullOrEmpty(user.CardNumber))
            {
                ShowError("Username is required");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Validate if user confirm register delete
        /// </summary>
        /// <returns>True if ok was pressed</returns>
        private bool ConfirmDelete()
        {
            return _dialogService.Confirm("Are you sure you want to delete this user?");
        }

        private void ShowError(string message)
        {
            _dialogService.ShowError(message);
        }
        private void ClearFields()
        {
            Username = string.Empty;
            CardNumber = string.Empty;
            IsActive = false;
        }

        private void ShowSelectedUser()
        {
            if (SelectedUser == null)
                return;
            Username = SelectedUser.Fullname;
            CardNumber = SelectedUser.CardNumber;
            IsActive = SelectedUser.IsActive;
        }
    }
}
