using DiceRoller.Models;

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
            try
            {

                int l = (int)Dado_Picker.SelectedItem;

                Dado d = new Dado(l);

                d.Rolar();

                Nr_Dado.Text = Convert.ToString(d.LadoSorteado);
            }
            catch(Exception r) 
            {
                Console.WriteLine(r.ToString());
            }

            /*
            int lados;

            lados = (int)Dado_Picker.SelectedItem;

            Random r = new Random();

            int ladoAleatorio = r.Next(1, lados +1);

            Nr_Dado.Text = ladoAleatorio.ToString();

            */

        }
    }
}


