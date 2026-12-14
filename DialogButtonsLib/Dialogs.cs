namespace DialogButtonsLib
{
    public abstract class Dialog
    {
        public abstract Button CreateButton();

        public void Render()
        {
            Button okButton = CreateButton();
            Console.WriteLine("Діалогове вікно:");
            Console.WriteLine(okButton.Draw());
            Console.WriteLine(okButton.OnClick());
        }
    }

    public class WindowsDialog : Dialog
    {
        public override Button CreateButton()
        {
            return new WindowsButton();
        }
    }

    public class IOSDialog : Dialog
    {
        public override Button CreateButton()
        {
            return new IOSButton();
        }
    }

    public class AndroidDialog : Dialog
    {
        public override Button CreateButton()
        {
            return new AndroidButton();
        }
    }
}
