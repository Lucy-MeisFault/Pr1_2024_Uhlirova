using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Collections.Generic;

namespace kin
{
    public partial class MainWindow : Window
    {
        string Equasion = "";              // MUST be initialized
        List<int> ints = new List<int>();


        private void Number_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            string newthingy = clickedButton.Content.ToString();

            // number
            if (int.TryParse(newthingy, out int value))
            {
                Equasion += newthingy;
                Label.Content = Equasion;
            }
            else
            {
                switch (newthingy)
                {
                    case "+":
                        if (Equasion != "")
                        {
                            ints.Add(int.Parse(Equasion));
                            Equasion = "";
                            Label.Content = "+";
                        }
                        break;

                    case "=":
               
                        if (Equasion != "")
                        {
                            ints.Add(int.Parse(Equasion));
                        }
                        int sum = 0;
                        foreach (int n in ints)
                        {
                            sum += n;
                        }

                        Label.Content = sum.ToString();


                        ints.Clear();
                        Equasion = "";
                        break;
                }
            }
        }
    }
}
