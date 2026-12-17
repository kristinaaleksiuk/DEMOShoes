using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace DemoShoes
{
    
    public static DEMOShoesEntities Context = new DEMOShoesEntities();

    public static Frame MainFrame { get; set; }

    public static Users CurrentUser { get; set; }
 
}
