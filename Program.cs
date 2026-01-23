namespace Enums_Hill_Adam
{

    enum Months
    {
        Jan = 1,
        Feb, 
        Mar,
        Apr,
        May,
        Jun,
        Jul,
        Aug,
        Sep,
        Oct,
        Nov,
        Dec,
    }

     class Program
    {
        static void Main(string[] args)
        {
            // Explicitly casting the Enum member 'Dec' to an integer.
            // Note: If Jan=0, then Dec will be 11.
            int myBirthMonth = (int)Months.Dec;
            int myBirthDay = 23;
            int myBirthYear = 1997;

            // Using the $ prefix to inject variables directly into a string.
            string myBirthdayDate = $"My birthday is on {myBirthMonth}/{myBirthDay}/{myBirthYear}";

            // WriteAllText creates a file or overwrites it if it already exists.
            File.WriteAllText("myFile.txt", "This is my text file!\n");
            // ReadAllText reads the entire file content into a string for the console.
            Console.WriteLine(File.ReadAllText("myFile.txt"));

            // AppendAllText adds text to the end of the file without deleting what is already there.
            File.AppendAllText("myFile.txt", "WooHoo more text added to file !\n");
            Console.WriteLine(File.ReadAllText("myFile.txt"));

            // Check if the file already exists to avoid errors.
            if (!File.Exists("newFile.txt"))
            {
                // If it doesn't exist, create a copy of the original file.
                File.Copy("myFile.txt", "newFile.txt");
            }
            else
            {
                // If it DOES exist, replace its content with the original and create a backup.
                // Syntax: File.Replace(source, destination, backup)
                File.Replace("newFile.txt", "myFiletxt", "backupFile.txt");
            }

            // Adding the interpolated birthday string to the new file.
            File.AppendAllText("newFile.txt", myBirthdayDate);
            Console.WriteLine(File.ReadAllText("newFile.txt"));
        }
    }
}
