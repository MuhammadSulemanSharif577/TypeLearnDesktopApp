
using Microsoft.Win32;
using TypeLearnDesktopApp.Services.Interfaces;

namespace TypeLearnDesktopApp.Services
{
    public class WpfFilePickerService : IFilePickerService
    {
        public string? SelectDocument()
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Select Study Material",
                Filter = "Text Documents (*.txt)|*.txt",
                Multiselect = false,
                CheckFileExists = true
            };

            bool? result = dialog.ShowDialog();

            return result == true
                ? dialog.FileName
                : null;
        }
    }
}
