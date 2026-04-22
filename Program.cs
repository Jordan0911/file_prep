using System.Data;

namespace file_prep
{
    internal class Program
 {
     static int Transplantation_average()
     {
         int result = 0,workhorse=0;
         List<int> filtered_data = new List<int>();
         if (!File.Exists("trasplant.txt"))
         {
             using (StreamWriter sw = new StreamWriter("trasplant.txt", true))
             {
                 sw.WriteLine("placeholder");
                 sw.WriteLine("placeholder");
                 sw.WriteLine("placeholder");
             }
         }
         string[] raw_data = File.ReadAllLines("trasplant.txt");
         if (raw_data[0] == "Placeholder")
         {
             Console.WriteLine("No data found in the File");
             return 0;
         }
         int[] data= new int[raw_data.Length];
         for(int i = 0; i < data.Length; i++)
         {
             workhorse= Convert.ToInt32(raw_data[i]);
             data[i] = workhorse;               
         }
         for (int i = 0; i < data.Length; i++) 
         {
             if (data[i] % 2 == 0)
             {
                 filtered_data.Add(data[i]);
                 result += data[i];
             }            
         }
         result/=filtered_data.Count;
         return result;
     }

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
             List<string> data = new List<string>();
             if (!File.Exists("system_info.txt"))
             {
                 using (StreamWriter sw = new StreamWriter("system_info.txt", true))
                 {
                     sw.WriteLine("placeholder");
                     sw.WriteLine("placeholder");
                     sw.WriteLine("placeholder");
                 }
             }
             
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
         string[] array = {"1", "2", "3", "4", "5"};
         string decision = "";


         if (File.Exists("prezzi.dat") == true)
         {
             Console.WriteLine("Do you wish to overwrite or not?");
             decision=Console.ReadLine();
             
             if(decision == "y")
             {
                 File.WriteAllLines("prezzi.dat",array);
             }
             else
             {
                 using (StreamWriter sw = new StreamWriter("log.txt", true))
                 {
                     for(int i = 0; i < array.Length; i++)
                     {
                         sw.WriteLine(array[i]);
                     }
                     
                 }
             }
         }
         else
         {
             using (StreamWriter sw = new StreamWriter("log.txt", true))
             {
                 File.WriteAllLines("prezzi.dat", array);
             }
         }
     }



     static void Main(string[] args)
     {
         int n = File_prep();
         Console.WriteLine($"code executed with a total of {n} characters ");
         Figment_storer();
         Console.WriteLine(Transplantation_average());
     }
 }
}
