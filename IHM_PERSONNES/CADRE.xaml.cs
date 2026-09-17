using COORDINATION;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace IHM_PERSONNES
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class CADRE : Window
    {
        public COORDINATION.COORDINATION La_Coordination = new COORDINATION.COORDINATION();

        public CADRE()
        {
            DataContext = La_Coordination;
            La_Coordination.Charge_Liste_Personnes();
            InitializeComponent();
        }
    }
}