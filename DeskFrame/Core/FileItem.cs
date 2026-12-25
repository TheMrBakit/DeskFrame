using System.ComponentModel;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using System.Windows;
using Brushes = System.Windows.Media.Brushes;
using Brush = System.Windows.Media.Brush;
using Color = System.Windows.Media.Color;

namespace DeskFrame.Core
{
    public class FileItem : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private bool _isMoveBarVisible;
        private bool _isSelected;
        private bool _isRenaming = false;
        public bool IsNotRenaming => !_isRenaming;
        public bool IsFolder { get; set; }
        private Brush _background = Brushes.Transparent;
        private static readonly Brush SelectedBrush = CreateSelectedBrush();
        private static Brush CreateSelectedBrush() { var b = new SolidColorBrush(Color.FromArgb(50, 255, 255, 255)); b.Freeze(); return b; }
        private int _maxHeight = 40;
        private TextTrimming _textTrimming = TextTrimming.CharacterEllipsis;
        private string? _displayName;
        private string _name = string.Empty;
        public string? FullPath { get; set; }
        public BitmapSource? Thumbnail { get; set; }
        public DateTime DateModified { get; set; }
        public DateTime DateCreated { get; set; }
        public string? FileType { get; set; }
        public long ItemSize { get; set; }
        public string DisplaySize { get; set; } = string.Empty;

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
                OnPropertyChanged(nameof(DisplayName));
            }
        }

        public bool IsRenaming
        {
            get => _isRenaming;
            set
            {
                _isRenaming = value;
                OnPropertyChanged(nameof(IsRenaming));
                OnPropertyChanged(nameof(IsNotRenaming));
            }
        }
        public bool IsMoveBarVisible
        {
            get => _isMoveBarVisible;
            set
            {
                if (_isMoveBarVisible != value)
                {
                    _isMoveBarVisible = value;
                    OnPropertyChanged(nameof(IsMoveBarVisible));
                }
            }
        }
        public string DisplayName
        {
            get => _name;
            set
            {
                _displayName = value;
                OnPropertyChanged(nameof(DisplayName));
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    Background = _isSelected ? SelectedBrush : Brushes.Transparent;

                    OnPropertyChanged(nameof(IsSelected));
                    OnPropertyChanged(nameof(Background));
                }
            }
        }

        public Brush Background
        {
            get => _background;
            set
            {
                _background = value;
                OnPropertyChanged(nameof(Background));
            }
        }

        public int MaxHeight
        {
            get => _maxHeight;
            private set
            {
                _maxHeight = value;
                OnPropertyChanged(nameof(MaxHeight));
            }
        }

        public TextTrimming TextTrimming
        {
            get => _textTrimming;
            private set
            {
                _textTrimming = value;
                OnPropertyChanged(nameof(TextTrimming));
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
