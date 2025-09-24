namespace CONTADOR.MANUAL
{
    public partial class MainPage : ContentPage
    {
        //_conteo de 
        private int _conteo;

        public MainPage()
        {
            InitializeComponent();
            _conteo = 0;
            conteolabel.Text = _conteo.ToString();
        }
        private void Button_Clicked(object sender, EventArgs e)
        {
            _conteo = 0;
            conteolabel.Text = _conteo.ToString();
        }

        private void Button_Clicked_1(object sender, EventArgs e)
        {
            _conteo++;
            conteolabel.Text = _conteo.ToString();
        }

    }

}

