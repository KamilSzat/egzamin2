namespace egzamin2
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();

            slValue1.ValueChanged += Slider_ValueChanged;
            slValue2.ValueChanged += Slider_ValueChanged;
            slValue3.ValueChanged += Slider_ValueChanged;
            /*************************************************************
            nazwa funckji: Slider_ValueChanged
            opis funkcji: wypisuje wartoś suwaków kótre są od 0 do 255 i są ustawiane 
                          przez użytkownika
            parametr: brak
            zwracany typ: brak
            autor: Kamil Szat
            *************************************************************/
            buttPobierz.Clicked += ButtPobierz_Clicked;

           /*************************************************************
            nazwa funckji: ButtPobierz_Clicked
            opis funkcji: po kliknięciu przycisku "Pobierz" pobiera dane z 
                            suwaków i zmienia prostokon w kolor ustawiony na nich
            parametr: brak
            zawracany typ: brak
            autor: Kamil Szat
            
            *************************************************************/
        }

        private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
          int r = (int) slValue1.Value;
          int g = (int) slValue2.Value;
          int b = (int) slValue3.Value;

            lblR.Text = r.ToString();
            lblG.Text = g.ToString();
            lblB.Text = b.ToString();
            
            box1.Color = Color.FromRgb(r,g, b);
            /**************************************************************
            nazwa funkcji: Slider_ValueChanged
            opis funkcji: Ustawia wartości kolorów RGB na podstawie suwaków i aktualizuje kolor podglądu w polu box1.
            parametry: sender – obiekt, który wywołał zdarzenie
                                 e – dane zdarzenia ValueChanged
            zwracany typ: brak
            autor: Kamil Szat
            **************************************************************/

        }
        private void ButtPobierz_Clicked(object sender, EventArgs e)
        {
            box2.Color = box1.Color;

            int r = (int)slValue1.Value;
            int g = (int)slValue2.Value;
            int b = (int)slValue3.Value;

            lblRGB.Text = $"{r}, {g}, {b}";
            /**************************************************************
            nazwa funkcji: ButtPobierz_Clicked
            opis funkcji: Kopiuje kolor z box1 do box2 i wyświetla wartości RGB w etykiecie lblRGB.
            parametry: sender – obiekt, który wywołał zdarzenie
                       e – dane zdarzenia EventArgs
            zwracany typ: brak
            autor: Kamil Szat
            **************************************************************/
        }
    }
}
