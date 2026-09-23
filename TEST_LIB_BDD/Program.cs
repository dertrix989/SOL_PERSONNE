using LIB_BDD_PERSONNES;
using Bogus;

namespace TEST_LIB_BDD
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Faker Generateur = new Faker("en");
            

            BDD_PERSONNES.Get_Instance().Delete_All().Wait();

            for (int index = 0; index < 200; index++)
            {
                BDD_PERSONNES.Get_Instance().Ajouter_Personne(Generateur.Name.FirstName(), Generateur.Name.LastName()).Wait();
            }


            BDD_PERSONNES.Get_Instance().Get_All_Personnes().Wait();

        }
    }
}
