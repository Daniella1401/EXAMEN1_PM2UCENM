namespace EXAMEN1_PM2UCENM
{
    public partial class App : Application
    {
        static Controller.EmpleadosController database;

        public static Controller.EmpleadosController Database
        {
            get
            {
                if (database == null)
                {
                    database = new Controller.EmpleadosController();
                }

                return database;
            }

        }


        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.PageInicio());
        }
    }
}
