using AlcivarAldazBedoyaMasapantaNavarrete.Models;

namespace AlcivarAldazBedoyaMasapantaNavarrete
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            // Lista de productos con 5 elementos
            List<Producto> productos = new List<Producto>
            {
                new Producto { Name = "Harry Potter", Description = "El niño que vivió" },
                new Producto { Name = "Varita de Saúco", Description = "La varita más poderosa del mundo" },
                new Producto { Name = "Sombrero Seleccionador", Description = "Determina la casa de cada estudiante" },
                new Producto { Name = "Capa de Invisibilidad", Description = "Te hace invisible al mirar" },      // ✅ NUEVO
                new Producto { Name = "Piedra de la Resurrección", Description = "Trae a los seres queridos del más allá" } // ✅ NUEVO
            };

            listaProductos.ItemsSource = productos;
            listaProductos.ItemTapped += OnItemTapped;
        }

        private async void OnItemTapped(object sender, ItemTappedEventArgs e)
        {
            if (e.Item == null) return;

            var producto = (Producto)e.Item;

            string mensaje = $"✨ Has seleccionado:\n\n" +
                             $"🔮 {producto.Name}\n" +
                             $"📜 {producto.Description}\n\n" +
                             $"⚡ Que la magia te acompañe.";

            await DisplayAlert("Catálogo Mágico", mensaje, "Aceptar");

            ((ListView)sender).SelectedItem = null;
        }
    }
}