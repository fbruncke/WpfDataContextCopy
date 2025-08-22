using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfDataContextCopy
{
    //My own delegate to inform the UI about property changes
    public delegate void FrankPropertyChangedEventHandler(object? sender, PropertyChangedEventArgs e);

    public  class FranksWindow : Window
    {

		private Object? franksDataContext = null;

		public Object? FranksDataContext
        {
			get { return franksDataContext; }
			set { 
				franksDataContext = value;

				INoifyFrankPropertyChanged? context = franksDataContext as INoifyFrankPropertyChanged;
				if (context != null)
				{
                    context.PropertyChanged += Context_PropertyChanged;
                }
			
			}
		}

        private void Context_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            //basic C# code
            Debug.WriteLine($"Property name: {e.PropertyName} of Object: {sender?.GetType()?.Name} changed" );

            //Ugly C# reflection code, this is very hardcoded, dont ever copy/paste
            Type? t = sender?.GetType();
            PropertyInfo[] props = t.GetProperties();

            var prop = props[0];//index is hardcoded
            if (prop.GetIndexParameters().Length == 0)
                Debug.WriteLine("   {0} ({1}): {2}", prop.Name,
                                  prop.PropertyType.Name,
                                  prop.GetValue(sender));

            //Hard cast, dont ever do this
            (sender as MainWindow).tbValue.Text = (String)prop.GetValue(sender);
        }
    }
}
