using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Redun3
{
    public class AppViewModel
    {
		private object _CurrentView;

		public object CurrentView
		{
			get { return _CurrentView; }
			set { _CurrentView = value; }
		}

	}
}
