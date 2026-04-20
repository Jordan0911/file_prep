using System.Data;

namespace file_prep
{
    internal class Program
    {

        static int File_prep()
        {

            
            int n_characters = 0;

            {
                string dir = "Configurazione", file = "impostazioni.log";

                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                file = Path.Combine(dir, file);

                if (File.Exists(file))
                {
                    File.Delete(file);
                }
                else
                {
                    using (StreamWriter sw = new StreamWriter("log.txt", true))
                    {

                    }
                }
                List<string> data = new List<string>();

                using (StreamReader sr = new StreamReader("system_info.txt"))
                {
                    string line = sr.ReadLine();

                    while (line != null)
                    {
                        data.Add(line);
                        line = sr.ReadLine();
                    }
                }
                using (StreamWriter sw = new StreamWriter("log.txt", true))
                {


                    sw.WriteLine($"[Session Start] {DateTime.Now}");
                    sw.WriteLine($"USER => {data[0]}");
                    sw.WriteLine($"SYSTEM => {data[1]}");
                    sw.WriteLine($"RESOLUTION => {data[2]}");
                    sw.WriteLine("LANGUAGE => ENG");
                    sw.WriteLine("LEVEL => ADMIN");
                    sw.WriteLine("AUTOSAVE => ACTIVE");
                    sw.WriteLine("------------------");
                    sw.WriteLine("EOF");
                }
                string[] datiArray = File.ReadAllLines("log.txt");
                for (int i = 0; i < datiArray.Length; i++)
                {
                    for (int j = 0; j < datiArray[i].Length; j++)
                    {
                        n_characters++;
                    }
                }

                return n_characters;

            }
            
        }
        static void Figment_storer()
        {
            int[] array = {1,2,3,4,5 };



            if (File.Exists("prezzi.dat") == true)
            {
                Console.WriteLine("Do you wish to overwrite or not?");
                if(Console.ReadLine=="y")
            }
        }

    
       
        static void Main(string[] args)
        {
            int n = File_prep();
            Console.WriteLine($"code executed with a total of {n} characters ");

        }
    }
}
