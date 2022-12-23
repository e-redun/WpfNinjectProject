using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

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

		Window MainWindow;

		public AppViewModel(Application application, Window mainWindow)
		{

			MainWindow = mainWindow;

			MyViewModel myView = new MyViewModel(application, mainWindow);

			CurrentView = myView;
		}
	}
}