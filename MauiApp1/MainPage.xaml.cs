namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
        private void BotonCalcular(object sender, EventArgs e)
        {
            decimal Km_Recorridos = Convert.ToDecimal(EntryKm.Text);
            decimal LitrosCombustible = Convert.ToDecimal(Entry_Lconsumidos.Text);

            decimal ConsumoLitros = (LitrosCombustible / Km_Recorridos) * 100;
            decimal ConsumoKm = (Km_Recorridos / LitrosCombustible);

            Consumo100Km.Text = $"{ConsumoLitros:N2} Litros/100 km";
            LitrosConsumidos.Text = $"{ConsumoKm:N2} Kilometros";
        }

        private void BotonBorrar(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            Consumo100Km.Text = String.Empty;
            LitrosConsumidos.Text = String.Empty;
            EntryKm.Text = String.Empty;
            Entry_Lconsumidos.Text = String.Empty;
        }


    }
}
