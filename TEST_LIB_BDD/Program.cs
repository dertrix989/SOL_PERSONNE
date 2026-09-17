using LIB_BDD_PERSONNES;
using Bogus;

namespace TEST_LIB_BDD
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Faker Generateur = new Faker("fr");
            BDD_PERSONNES Base = new BDD_PERSONNES();

            //Base.Delete_All();

            //for (int index = 0; index < 100; index++)
            //{
            //    Base.Ajouter_Personne(Generateur.Name.FirstName(), Generateur.Name.LastName());
            //}


            //Base.Get_All_Personnes().ForEach((x) => Console.WriteLine(x.Nom));

        }
    }
}
