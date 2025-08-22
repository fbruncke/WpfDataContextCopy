using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfDataContextCopy
{   

    internal interface INoifyFrankPropertyChanged
    {
        event FrankPropertyChangedEventHandler? PropertyChanged;
    }
}
