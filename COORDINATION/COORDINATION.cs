using LIB_BDD_PERSONNES;
namespace COORDINATION
{
    public class COORDINATION : NOTIFIABLE
    {
		BDD_PERSONNES Base = new BDD_PERSONNES();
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

		public void Charge_Liste_Personnes()
		{
			liste_personnes = Base.Get_All_Personnes();
		}


		public void Ajoute_Personne(string P_nom, string P_prenom)
		{
			Base.Ajouter_Personne(P_nom, P_prenom);
			Charge_Liste_Personnes();
		}

		public void Modifier_Personne(int P_id, string P_nom, string P_prenom)
		{
			Base.Modifier_Personne(P_id, P_nom, P_prenom);
			Charge_Liste_Personnes();
		}

		public void Supprimer_Personnes(int P_id)
		{
			Base.Suprimer_Personne(P_id);
			Charge_Liste_Personnes();
		}
	}
}
