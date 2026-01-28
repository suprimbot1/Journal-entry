using System;

namespace MauiApp6.Services
{
    public class ThemeService
    {
        private string _currentTheme = "light";
        public event Action? OnThemeChanged;

        public string CurrentTheme
        {
            get => _currentTheme;
            set
            {
                if (_currentTheme != value)
                {
                    _currentTheme = value;
                    NotifyThemeChanged();
                }
            }
        }

        public void ToggleTheme()
        {
            CurrentTheme = _currentTheme == "light" ? "dark" : "light";
        }

        private void NotifyThemeChanged()
        {
            OnThemeChanged?.Invoke();
        }

        public string GetThemeClass()
        {
            return _currentTheme == "dark" ? "dark-mode" : "light-mode";
        }
    }
}
