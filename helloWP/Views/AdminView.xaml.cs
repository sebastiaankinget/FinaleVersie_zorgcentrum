using infrastructuur;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Zorgcentrum.BuildingBlocks.Result;
using Zorgcentrum.domein;

namespace helloWP.Views
{
    /// <summary>
    /// Interaction logic for AdminView.xaml
    /// </summary>
    public partial class AdminView : UserControl
    {
        private readonly Zorgcentrum.domein.IAfsprakenRepository _afspraakRepository;

        public AdminView()
        {
            InitializeComponent();

            _afspraakRepository = new AfsprakenRepository();

            Result<IReadOnlyCollection<Afspraak>> result = _afspraakRepository.GetAfspraken();

        

        ObservableCollection<Afspraak> afsprakenCollection = new ObservableCollection<Afspraak>(result.Value);

           Afsprakendatagrid.ItemsSource = afsprakenCollection;

        }

    
    }
}
