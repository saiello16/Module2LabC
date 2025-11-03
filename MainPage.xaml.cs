namespace Module2LabC
{
    public partial class MainPage : ContentPage
    {
        
        string theCode = "";
        string theMessage = "";
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnDotClicked(object? sender, EventArgs e)
        { 
            theCode += ".";
            codeLbl.Text = theCode;
        }
        private void OnDashClicked(object? sender, EventArgs e)
        {
            theCode += "-";
            codeLbl.Text = theCode;
        }
        private void OnSpaceClicked(object? sender, EventArgs e)
        {
            theMessage += Morse.MorseCoder(theCode);
            MessageLbl.Text = theMessage;
            theCode = "";
        }
    }
}
