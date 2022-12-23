using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Redun4
{
    public class MyViewModel
    {

        public MyViewModel(Application application, Window mainWindow)
        {


            MessageBox.Show(application.MainWindow.ToString());
        }
    }
}
