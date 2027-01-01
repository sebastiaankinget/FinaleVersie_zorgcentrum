using helloWP.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;
using helloWP.Views;

namespace helloWP.Commands
{
    class UpdateViewCommand : ICommand
    {

        private MainViewModel viewModel;

        public UpdateViewCommand(MainViewModel viewModel)
        {
            this.viewModel = viewModel;
        }

        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
                    if (parameter.ToString() == "MaakAfspraak")
            {
                viewModel.SelectedViewModel = new MaakAfspraakViewModel();
            }

            else if (parameter.ToString() == "ReadOnly")
            {
                viewModel.SelectedViewModel = new ReadOnlyViewModel();
            }
            else if (parameter.ToString() == "Admin")
            {
                viewModel.SelectedViewModel = new AdminViewModel();
            }


    

        }
    }
}