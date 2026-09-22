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
        FENETRE_AJOUTER Fenetre_Ajouter;
        FENETRE_MODIFIER Fenetre_Modifier;
        FENETRE_SUPPRIMER Fenetre_Supprimer;



        public CADRE()
        {
            DataContext = La_Coordination;
            InitializeComponent();
            
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                tbx_connexion.Text = "CONNEXION....";
                Cursor = Cursors.Wait;
                await La_Coordination.Charge_Liste_Personnes();
                Cursor = Cursors.Cross;
                tbx_connexion.Text = "CONNECTE";

            }
            catch (Exception E)
            {
                MessageBox.Show(E.Message);
            }
        }

        public void Afficher_Fenetre_Ajouter(Window P_Fenetre)
        {
            P_Fenetre = new FENETRE_AJOUTER(this);
            P_Fenetre.Show();
        }

        public void Afficher_Fenetre_Modifier(Window P_Fenetre)
        {
            P_Fenetre = new FENETRE_MODIFIER(this);
            P_Fenetre.Show();
        }

        public void Afficher_Fenetre_Supprimer(Window P_Fenetre)
        {
            P_Fenetre = new FENETRE_SUPPRIMER(this);
            P_Fenetre.Show();
        }

        private void BtnAjouter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Afficher_Fenetre_Ajouter(Fenetre_Ajouter);
                this.IsEnabled = false;

            }
            catch (Exception E)
            {
                MessageBox.Show(E.Message);
            }

        }

        private void BtnModifier_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (La_Coordination.personne_select == null)
                {
                    throw new Exception("erreur : vous devez selectionne une personne dans la liste");
                }
                Afficher_Fenetre_Modifier(Fenetre_Modifier);
                this.IsEnabled = false;

            }
            catch (Exception E)
            {
                MessageBox.Show(E.Message);
            }

        }

        private void BtnSupprimer_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                if (La_Coordination.personne_select == null)
                {
                    throw new Exception("erreur : vous devez selectionne une personne dans la liste");
                }
                Afficher_Fenetre_Supprimer(Fenetre_Supprimer);
                this.IsEnabled = false;

            }
            catch (Exception E)
            {
                MessageBox.Show(E.Message);
            }
        }


    }
}