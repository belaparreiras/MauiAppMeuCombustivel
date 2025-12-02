namespace MauiAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                double etanol = Convert.ToDouble(txt_etanol.Text);
                double gasolina = Convert.ToDouble(txt_gasolina.Text);

                string msg = "";

                if (etanol <= (gasolina * 0.7))
                {
                    msg = "Compensa abastecer com Etanol";
                }
                else
                {
                    msg = "Compensa abastecer com Gasolina";
                }

                DisplayAlertAsync("Calculado", msg, "Ok");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Ops", ex.Message, "Fechar");
            } //Fecha catch
        } // Fecha método
    } // Fecha classe
} //Fecha namespace
