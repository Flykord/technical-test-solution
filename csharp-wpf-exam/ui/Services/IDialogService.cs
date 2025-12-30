using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ui.Services
{
    public interface IDialogService
    {
        bool Confirm(string message, string title = "Confirm");
        void ShowError(string message, string title = "Error");
        void ShowInfo(string message, string title = "Info");
    }
}
