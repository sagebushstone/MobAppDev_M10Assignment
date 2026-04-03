using M10AssignmentBushstone.Views;

namespace M10AssignmentBushstone
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new MainPage());
        }
    }
}
