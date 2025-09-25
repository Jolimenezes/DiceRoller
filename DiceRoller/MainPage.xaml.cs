namespace DiceRoller
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void RollerBtn_Clicked(object sender, EventArgs e)
        {
            int lados = (int)Dado_Picker.SelectedItem;

            Random r = new Random();

            int ladoAleatorio = r.Next(1, lados +1);

            Nr_Dado.Text = ladoAleatorio.ToString();



        }
    }
}


