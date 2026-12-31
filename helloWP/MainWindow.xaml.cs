using helloWP.ViewModels;
using infrastructuur;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Zorgcentrum.BuildingBlocks.Result;
using Zorgcentrum.domein;
using Zorgcentrum.Domein;

namespace ZorgcentrumWpf
{
    public partial class MainWindow : Window
    {
        private readonly Zorgcentrum.domein.IAfsprakenRepository _afspraakRepository;
        public MainWindow()
        {
            InitializeComponent(); // Now recognized if other issues are fixed  

            DataContext = new MainViewModel();

            _afspraakRepository = new AfsprakenRepository();

          Result<IReadOnlyCollection<Afspraak>> result = _afspraakRepository.GetAfspraken();



      //      ObservableCollection<Afspraak> afsprakenCollection = new ObservableCollection<Afspraak>(result.Value);

    //        Afsprakendatagrid.ItemsSource = afsprakenCollection;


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
