using System.ComponentModel;

namespace StudyFlow.Models
{
    public class User : INotifyPropertyChanged
    {
        private string _avatarPath = "/Assets/default_user.png";
        private string? _username;
        private string? _userId;

        public string? Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(nameof(Username)); }
        }

        public string? UserId
        {
            get => _userId;
            set { _userId = value; OnPropertyChanged(nameof(UserId)); }
        }

        public string AvatarPath
        {
            get => _avatarPath;
            set
            {
                _avatarPath = string.IsNullOrWhiteSpace(value)
                    ? "/Assets/default_user.png"
                    : value;

                OnPropertyChanged(nameof(AvatarPath));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
