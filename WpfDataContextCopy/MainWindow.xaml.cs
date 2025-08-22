using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfDataContextCopy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : FranksWindow, INoifyFrankPropertyChanged
    {
        #region constructor
        public MainWindow()
        {
            InitializeComponent();

            FranksDataContext = this;
        }
        #endregion

        #region INotify databinding eventhandler
        public event FrankPropertyChangedEventHandler? PropertyChanged;

        private void ChangeFrank([CallerMemberName] string frankCallerMN = "")
        {
            PropertyChanged?.Invoke( this, new PropertyChangedEventArgs(frankCallerMN) );
        }
        #endregion

        #region getter setters
        private string myFrankPropertyVal;

        public string MyFrankPropertyVal
        {
            get { return myFrankPropertyVal; }
            set { myFrankPropertyVal = value; ChangeFrank(); }
        }
        #endregion

        #region eventhandlers
        private void btnChangeVal_Click(object sender, RoutedEventArgs e)
        {
            MyFrankPropertyVal = "Hi D24 a new value";
        }
        #endregion
    }
}
