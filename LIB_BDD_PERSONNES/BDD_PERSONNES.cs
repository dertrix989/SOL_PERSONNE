using Dapper;
using Microsoft.Data.SqlClient;
namespace LIB_BDD_PERSONNES
{

    public class PERSONNE
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }

    }
    public class BDD_PERSONNES
    {


        static BDD_PERSONNES Instance = null;
  
        const string CHAINE_CONNEXION = "Server=tcp:sql-mf.database.windows.net,1433;" +
            "Initial Catalog=BDD_PERSONNES;Persist Security Info=False;User ID=USER_BDD;" +
            "Password=YOUR_PASSWORD;MultipleActiveResultSets=False;Encrypt=True;" +
            "TrustServerCertificate=False;Connection Timeout=30;";

        BDD_PERSONNES()
        {

        }

        public static BDD_PERSONNES Get_Instance()
        {
            if (Instance == null)
            {
                Instance = new BDD_PERSONNES();
            }
            return Instance;
        }


        public async Task<List<PERSONNE>> Get_All_Personnes()
        {
            using SqlConnection Base = new SqlConnection(CHAINE_CONNEXION);

            var rqt = "SELECT * from personne";

            var resultat = await Base.QueryAsync<PERSONNE>(rqt);

            return resultat.ToList();
        }

        public async Task Ajouter_Personne(string P_nom, string P_pernom)
        {
            using SqlConnection Base = new SqlConnection(CHAINE_CONNEXION);

            var rqt = "INSERT INTO personne (Nom, Prenom) values (@NOM, @PRENOM)";

            await Base.ExecuteAsync(rqt, new { NOM = P_nom, PRENOM = P_pernom });

        }

        public async Task Suprimer_Personne(int P_id)
        {
            using SqlConnection Base = new SqlConnection(CHAINE_CONNEXION);

            var rqt = "DELETE FROM personne where id = @ID";

            await Base.ExecuteAsync(rqt, new { ID = P_id });

        }

        public async Task<PERSONNE> Get_Personne_By_Id()
        {
            int P_id = 4;
            using SqlConnection Base = new SqlConnection(CHAINE_CONNEXION);

            var rqt = "SELECT * from personne where id = @ID";

            return await Base.QueryFirstAsync<PERSONNE>(rqt, new { ID = P_id });

        }


        public async Task Modifier_Personne(int P_id, string P_nom, string P_prenom)
        {
            using SqlConnection Base = new SqlConnection(CHAINE_CONNEXION);

            var rqt = "UPDATE personne set nom = @NOM,prenom = @PRENOM where id = @ID";

            await Base.ExecuteAsync(rqt, new {NOM = P_nom, PRENOM = P_prenom, ID = P_id});

        }

        public async Task Delete_All()
        {
            using SqlConnection Base = new SqlConnection(CHAINE_CONNEXION);

            var rqt = "DELETE FROM personne";

            await Base.ExecuteAsync(rqt);

        }
    }
}
