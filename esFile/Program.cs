namespace esFile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Es1 

            string cartella = "Configurazione", riga1, riga2, riga3, dataOra = DateTime.Now.ToString("dd/MM/yyyy|HH:mm:ss"); 
            string percorsoFile = Path.Combine(cartella, "impostazioni.log");

            if (!Directory.Exists(cartella))
            {
                Directory.CreateDirectory(cartella);
            }

            using (StreamWriter sw = new StreamWriter(percorsoFile))
            {
            }

            using (StreamReader sr = new StreamReader("info_sistema.txt"))
            {
                riga1 = sr.ReadLine();
                riga2 = sr.ReadLine();
                riga3 = sr.ReadLine();
            }

            using (StreamWriter sw = new StreamWriter(percorsoFile))
            {
                sw.WriteLine("[SESSION_START]" + dataOra);

                sw.WriteLine("UTENTE => " + riga1);
                sw.WriteLine("SISTEMA => " + riga2);
                sw.WriteLine("RISOLUZIONE => " + riga3);

                sw.WriteLine("LINGUA => IT");
                sw.WriteLine("LIVELLO => ADMIN");
                sw.WriteLine("AUTOSAVE => ATTIVO");

                sw.WriteLine("--------------------");
                sw.WriteLine("EOF");
            }

            string rigaTot = "";

            using (StreamReader sr = new StreamReader(percorsoFile))
            {
                string riga = sr.ReadLine();

                while (riga != null )
                {
                    rigaTot = rigaTot + riga;
                    riga = sr.ReadLine();                    
                }
            }

            Console.Write("Procedura completata: log generato correttamente " + rigaTot.Length);

            //Es2

            int[] prezzi = { 1, 2, 3, 4, 5 };
            int scelta;

            if (File.Exists("Prezzi.dat") == true)
            {
                Console.WriteLine("Cosa vuoi fare?: ");
                Console.WriteLine("1-Sovrascrivere i dati");
                Console.WriteLine("2-Aggiungere i dati");

                scelta = Convert.ToInt32(Console.ReadLine());

                if( scelta == 1)
                {
                    using (StreamWriter sw = new StreamWriter("Prezzi.dat"))
                    {
                    }
                }
                else
                {
                    using (StreamWriter sw = new StreamWriter("Prezzi.dat", true))
                    {
                    }
                }
            }
        }
    }
}
