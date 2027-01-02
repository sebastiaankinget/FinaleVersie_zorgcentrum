using infrastructuur;
using Microsoft.VisualBasic;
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

        
        private readonly Zorgcentrum.domein.IAfsprakenRepository _afspraakRepository = null;

       




        ObservableCollection<Afspraak> afsprakenCollection;
        public AdminView()
        {
            InitializeComponent();

            _afspraakRepository = new AfsprakenRepository();

            Result<IReadOnlyCollection<Afspraak>> result = _afspraakRepository.GetAfspraken();

        
         afsprakenCollection = new ObservableCollection<Afspraak>(result.Value);

            Afsprakendatagrid.ItemsSource = afsprakenCollection;

         



        }

        private void FilterAfspraakId_Click(object sender, RoutedEventArgs e)
        {
            string minimumasstring = minAfspraakId.Text;

            int minimum;

            bool isminNumeric = int.TryParse(minimumasstring, out minimum);




            string maximumasstring = maxAfspraakId.Text;

            int maximum;

            bool ismaxNumeric = int.TryParse(maximumasstring, out maximum);



            if (minimumasstring == "" || maximumasstring == "")
            {
                MessageBox.Show("beide textblokken moeten ingevuld zijn");



            }
            else
            {
                if (isminNumeric == false && ismaxNumeric == false)
                {
                    MessageBox.Show("er mogen alleen cijfers in een textblok");
                    minAfspraakId.Text = "";
                    maxAfspraakId.Text = "";
                }

                else
                {
                    if (minimum > maximum)
                    {
                        MessageBox.Show("de tweede textblok moet een groter waarde hebben dan de eerste");

                        minAfspraakId.Text = "";
                        maxAfspraakId.Text = "";
                    }

                    else
                    {
                        var AfspraakIdFilter = afsprakenCollection.Where(a => a.Afspraakid >= minimum && a.Afspraakid <= maximum);


                        Afsprakendatagrid.ItemsSource = AfspraakIdFilter;


                        minAfspraakId.Text = "";
                        maxAfspraakId.Text = "";
                    }
                }
            }
        }
        private void FilterAfdeling_Click(object sender, RoutedEventArgs e)
        {
            
            
                string Afdeling = afdelingTextBox.Text.ToUpper();


                var AfdelingFilter = afsprakenCollection.Where(a => a.AfdelingCode == Afdeling);


            if (Afdeling == "") {

                MessageBox.Show("dit textblok moet ingevuld zijn");
            
            }
            else
            {

                Afsprakendatagrid.ItemsSource = AfdelingFilter;


                afdelingTextBox.Text = "";
            }

            

        }
        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            Afsprakendatagrid.ItemsSource = afsprakenCollection;


            minAfspraakId.Text = "";
            maxAfspraakId.Text = "";

            afdelingTextBox.Text = "";


        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
