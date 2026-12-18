using System.Windows.Controls;

namespace DemoShoes
{
    public class Core
    {
        public static DBshoesEntities Context = new DBshoesEntities();

        public static Frame MainFrame { get; set; }

        public static Users CurrentUser { get; set; }
    }
}