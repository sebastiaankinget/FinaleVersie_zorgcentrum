using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

using helloWP.ViewModels;

namespace ZorgcentrumWpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent(); // Now recognized if other issues are fixed  

            DataContext = new MainViewModel();
        }
    
       private void readonlyclicked(object sender, RoutedEventArgs e)
        {
            titleLabel.Visibility = Visibility.Collapsed;
            infoTextBlock.Visibility = Visibility.Collapsed;
            readOnlyButton.Visibility = Visibility.Collapsed;
            adminButton.Visibility = Visibility.Collapsed;

        }
        private void adminclicked(object sender, RoutedEventArgs e)
        {
            titleLabel.Visibility = Visibility.Collapsed;
            infoTextBlock.Visibility = Visibility.Collapsed;
            readOnlyButton.Visibility = Visibility.Collapsed;
            adminButton.Visibility = Visibility.Collapsed;

        }





    }
}
