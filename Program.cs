using static TP_MODUL5_103022400069.HaloGeneric;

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
            DataGeneric<string> dataNIM = new DataGeneric<string>("103022400069");
            dataNIM.PrintData();
        }
    }

    public class HaloGeneric
    {
        public void SapaUser(string X)
        {
            Console.WriteLine($"Halo user {X}");
        }
    public class DataGeneric<T>
        {
            private T data;
            public DataGeneric(T data)
            {
                this.data = data;
            }
            public void PrintData()
            {
                Console.WriteLine($"Data yang tersimpan adalah: {this.data}");
            }
        }
    }
}