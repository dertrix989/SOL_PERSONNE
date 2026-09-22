using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace IHM_PERSONNES
{
    /// <summary>
    /// Logique d'interaction pour FENETRE_MODIFIER.xaml
    /// </summary>
    public partial class FENETRE_MODIFIER : Window
    {
        public CADRE Fenetre_Principal;
        public FENETRE_MODIFIER(CADRE P_Cadre)
        {   
            Fenetre_Principal = P_Cadre;
            DataContext = Fenetre_Principal.La_Coordination;
            InitializeComponent();
        }

        private async void BtnModifier_Click(object sender, RoutedEventArgs e)
        {   

            try
            {   
                var id = Fenetre_Principal.La_Coordination.personne_select.Id;
                if (TxtNom.Text == string.Empty || TxtPrenom.Text == string.Empty)
                {
                    throw new Exception("Erreur : les champs nom et prenom ne peuvent pas être vide !");
                }
                Cursor = Cursors.Wait;
                await Fenetre_Principal.La_Coordination.Modifier_Personne(id, TxtNom.Text, TxtPrenom.Text);
                Cursor = Cursors.Arrow;
                Fenetre_Principal.IsEnabled = true;
                this.Close();

            }
            catch (Exception E)
            {
                MessageBox.Show(E.Message);
            }

        }


    }
}
