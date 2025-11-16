using OrganizadorEventos.Models;

namespace OrganizadorEventos
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {

        }

        private async void Button_Clicked(System.Object sender, System.EventArgs e)
        {

            try
            {
                Evento ev = new Evento
                {
                    NomeEvento = txt_nomeevento.Text,
                    LocalEvento = txt_local.Text,
                    CustoParticipante = Convert.ToDouble(txt_custo.Text),
                    QntParticipantes = Convert.ToInt32(stp_participantes.Value),
                    DataInicio = dtpck_dtinicio.Date,
                    DataTermino = dtpck_dttermino.Date,

                };
                
               await Navigation.PushAsync(new Views.Resumo()
                {
                    BindingContext = ev
                });

            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", ex.Message, "OK");
            }

            // Create a new ContentPage instance for the new window
            //var newWindowPage = new NavigationPage(new Views.Resumo());

            // Create a new Window with the new ContentPage as its content
            //var newWindow = new Window(newWindowPage);

            // Add the new window to the application's collection of active windows
            //Application.Current.OpenWindow(newWindow);


        }
    }

}
