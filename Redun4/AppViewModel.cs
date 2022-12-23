using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Redun4
{
    public class AppViewModel : ObservableObject
    {
		private object _CurrentView;

		public object CurrentView
		{
			get { return _CurrentView; }
			set { OnPropertyChanged(ref _CurrentView, value); }
		}
		

		private MyViewModel _MyVM;

		public MyViewModel MyVM
		{
			get { return _MyVM; }
			set { OnPropertyChanged(ref _MyVM, value); }
		}

		public AppViewModel(MainWindow mainWindow)
		{
			MyViewModel myView = new MyViewModel();

			CurrentView = myView;
		}
	}
}