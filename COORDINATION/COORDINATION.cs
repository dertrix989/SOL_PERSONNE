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

		public void Charge_Liste_Personnes()
		{
			liste_personnes = Base.Get_All_Personnes();
		}

	}
}
