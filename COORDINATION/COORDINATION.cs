using LIB_BDD_PERSONNES;
using System.Runtime.CompilerServices;
namespace COORDINATION
{
    public class COORDINATION : NOTIFIABLE
    {
		private List<PERSONNE> _liste_personnes;

		public List<PERSONNE> liste_personnes
		{
			get { return _liste_personnes; }
			set { 
				_liste_personnes = value;
				Signale_Changement();
			}
		}

		private PERSONNE _personne_select;

		public PERSONNE personne_select
		{
			get { return _personne_select; }
			set {
				_personne_select = value; 
				
			}
		}

		public async Task Charge_Liste_Personnes()
		{
			liste_personnes = await BDD_PERSONNES.Get_Instance().Get_All_Personnes();
		}


		public async Task Ajoute_Personne(string P_nom, string P_prenom)
		{
			await BDD_PERSONNES.Get_Instance().Ajouter_Personne(P_nom, P_prenom);
			await Charge_Liste_Personnes();
		}

		public async Task Modifier_Personne(int P_id, string P_nom, string P_prenom)
		{
			await BDD_PERSONNES.Get_Instance().Modifier_Personne(P_id, P_nom, P_prenom);
			await Charge_Liste_Personnes();
		}

		public async Task Supprimer_Personnes(int P_id)
		{
			await BDD_PERSONNES.Get_Instance().Suprimer_Personne(P_id);
			await Charge_Liste_Personnes();
		}
	}
}
