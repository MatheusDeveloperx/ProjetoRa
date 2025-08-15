
namespace ProjetoRA.Classes
{
    abstract class Usuario
    {
        public string Name { get; set; }
        public string RA { get; set; }

        public Usuario(string name, string rA)
        {
            Name = name;
            RA = rA;
        }

        public override string ToString()
        {
            return $"Usuário: {Name} \n RA: {RA}";
        }
    }
}
