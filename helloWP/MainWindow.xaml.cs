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
    


      private void readOnlyButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void adminButton_Click(object sender, RoutedEventArgs e)
        {
           
        }

      
    }
}
