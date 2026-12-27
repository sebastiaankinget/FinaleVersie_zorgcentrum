using System;
using System.Collections.Generic;
using System.Text;

namespace helloWP.ViewModels
{
   public class ReadOnlyViewModel : BaseViewModel
    {
        private BaseViewModel _selectedMainModel;

        public BaseViewModel SelectedMainModel
        {
            get { return _selectedMainModel; }
            set
            {
                _selectedMainModel = value;
               // OnPropertyChanged();
            }
        }
    }
}
