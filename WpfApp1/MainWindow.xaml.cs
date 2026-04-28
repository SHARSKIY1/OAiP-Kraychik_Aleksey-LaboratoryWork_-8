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

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public LinkedList<string> lenta = new LinkedList<string>();

        private void video_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string command = Tcommand.Text.Trim();
                if (command.StartsWith("upload"))
                {
                    int start = command.IndexOf("<");
                    int end = command.IndexOf(">");

                    if (start != -1 && end != -1 && start < end)
                    {
                        string pervideo = command.Substring(start + 1, end - start - 1);
                        lenta.AddFirst(pervideo);
                        VideoLenta.Items.Add(pervideo);
                        Tcommand.Clear();
                    }

                    History.Items.Add(command);
                }
                else
                {
                    History.Items.Add("Wrong Command");
                }

                if (command.StartsWith("watch"))
                {
                    if (lenta.Last != null)
                    {
                        string lastvideo = lenta.Last.Value;
                        MessageBox.Show(lastvideo);
                        lenta.RemoveLast();
                        VideoLenta.Items.Remove(lastvideo);
                        Tcommand.Clear();

                        History.Items.Add(command);
                    }
                }

                if (command.StartsWith("oldest"))
                {
                    if (lenta.First != null)
                    {
                        MessageBox.Show(lenta.Last.Value);
                        Tcommand.Clear();

                        History.Items.Add(command);
                    }
                }

                if (command.StartsWith("clear"))
                {
                    lenta.Clear();
                    VideoLenta.Items.Clear();
                    Tcommand.Clear();

                    History.Items.Add(command);
                }
            }
        }
    }
}