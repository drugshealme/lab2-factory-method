using DialogButtonsLib;

namespace DialogButtonsApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Виберіть стиль проєкту: 1 - Windows, 2 - iOS, 3 - Android");
            string choice = Console.ReadLine();

            Dialog dialog;
            if (choice == "1")
                dialog = new WindowsDialog();
            else if (choice == "2")
                dialog = new IOSDialog();
            else
                dialog = new AndroidDialog();

            dialog.Render();
            Console.ReadKey();
        }
    }
}
