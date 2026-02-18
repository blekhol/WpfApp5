using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            for (int i = 5; i <= 20; i++)
            {
                sorok.Items.Add(i);
                oszlopok.Items.Add(i);
            }
            for (int i = 1; i < 17; i++)
            {
                index.Items.Add(i);
            }
            sorok.SelectedItem = 12;
            oszlopok.SelectedItem = 12;
            index.SelectedItem = 3;


        }

		private void letrehoz_Click(object sender, RoutedEventArgs e)
		{
            for (int i = 0; i < asd.Children.Count; i++)
            {
                if (asd.Children[i] is CheckBox)
                {
                    asd.Children.RemoveAt(i);
                    i--;
                }
            }

            int sorokSzama = (int)sorok.SelectedItem;
            int oszlopokSzama = (int)oszlopok.SelectedItem;
            for (int r = 0;r < sorokSzama; r++)
            {
                for (int c = 0; c < oszlopokSzama; c++)
                {
                    CheckBox a = new CheckBox();
                    a.Margin = new Thickness(20 + c * 15, 90 + r * 15, 0, 0);

                    if (r == 0 || r == sorokSzama-1 || c == 0 || c == oszlopokSzama-1)
                    {
                        a.IsChecked = true;
                        a.IsEnabled = false;
                    }
                    if (r == 1 && c == 0 || c == oszlopokSzama-1 && r == sorokSzama-2)
                    {
                        a.IsChecked = false;
                    }

					asd.Children.Add(a);
				}
            }
		}

		private void mentes_Click(object sender, RoutedEventArgs e)
		{
            List<string> ki = [];

			int ind = (int)index.SelectedItem;
			int oszlopokSzama = (int)oszlopok.SelectedItem;

            string sor = "";
            int sz = 0;

            foreach (var item in asd.Children)
            {
                if (item is CheckBox)
                {
                    CheckBox a = (CheckBox)item;
                    sor += (bool)a.IsChecked ? "x" : " ";
                    sz++;
                }
				if (sz == oszlopokSzama)
                {
                    ki.Add(sor);
                    sz = 0;
                    sor = "";
                }
			}
			try
			{
				File.WriteAllLines($"lab{ind}.txt", ki);
				MessageBox.Show("Az állomány mentése sikeres");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
	}
}