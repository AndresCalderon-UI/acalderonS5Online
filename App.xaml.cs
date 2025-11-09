namespace acalderonS5Online
{
    public partial class App : Application
    {
        public static Utils.PersonRepo PersonRepoitory { get; private set; }
        
        public App(Utils.PersonRepo _personRepo)
        {
            InitializeComponent();
            PersonRepoitory = _personRepo;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Views.vPersona());
        }
    }
}