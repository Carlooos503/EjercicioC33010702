namespace EjercicioC33010702
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCalcularPromedioClicked(object sender, EventArgs e)
        {
            // 1. Validar que los 5 campos contengan números válidos
            if (double.TryParse(txtNota1.Text, out double c1) &&
                double.TryParse(txtNota2.Text, out double c2) &&
                double.TryParse(txtNota3.Text, out double c3) &&
                double.TryParse(txtNota4.Text, out double c4) &&
                double.TryParse(txtNota5.Text, out double c5))
            {
                // 2. Calcular la suma y el promedio
                double suma = c1 + c2 + c3 + c4 + c5;
                double promedio = suma / 5;

                // 3. Mostrar el promedio formateado a dos decimales
                lblResultado.Text = $"Promedio: {promedio:F2}";
            }
            else
            {
                // Notificación asíncrona si hay un valor no numérico o vacío
                await DisplayAlertAsync("Error", "Por favor ingrese calificaciones válidas en todos los campos.", "OK");
            }
        }
    }
}

