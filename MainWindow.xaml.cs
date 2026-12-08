using CommunityToolkit.WinUI.Collections;
using Microsoft.UI.Xaml;

namespace repro_ea381b6de0a1
{
    public sealed partial class MainWindow : Window
    {
        private AdvancedCollectionView view;

        public MainWindow()
        {
            InitializeComponent();

            view = new AdvancedCollectionView();

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);

            AppWindow.SetIcon("Assets/AppIcon.ico");

            RootFrame.Navigate(typeof(MainPage));
        }
    }
}
