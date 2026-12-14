namespace DialogButtonsLib
{
    public abstract class Button
    {
        public string text = "OK";
        public abstract string Draw();
        public abstract string OnClick();
    }

    public class WindowsButton : Button
    {
        public override string Draw()
        {
            return "[ " + text + " ]  (прямокутна кнопка Windows)";
        }

        public override string OnClick()
        {
            return "Windows: кнопку натиснуто, вікно закривається";
        }
    }

    public class IOSButton : Button
    {
        public override string Draw()
        {
            return "( " + text + " )  (кругла кнопка iOS)";
        }

        public override string OnClick()
        {
            return "iOS: кнопку натиснуто, вікно плавно ховається";
        }
    }

    public class AndroidButton : Button
    {
        public override string Draw()
        {
            return "< " + text.ToUpper() + " >  (кнопка Android з великими буквами)";
        }

        public override string OnClick()
        {
            return "Android: кнопку натиснуто, з'являється хвиля від дотику";
        }
    }
}
