namespace TP_MODUL5_103022400069
{
    class Program
    {
        static void Main(string[] args)
        {
            HaloGeneric halo = new HaloGeneric();

            Console.Write("Masukkan nama panggilan kamu: ");
            string namaPanggilan = Console.ReadLine();

            halo.SapaUser(namaPanggilan);
        }
    }

    public class HaloGeneric
    {
        public void SapaUser(string X)
        {
            Console.WriteLine($"Halo user {X}");
        }
    }
}