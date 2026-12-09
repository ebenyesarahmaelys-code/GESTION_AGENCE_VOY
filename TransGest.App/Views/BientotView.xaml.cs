using System.Windows.Controls;

namespace TransGest.App.Views;

public partial class BientotView : UserControl
{
    public BientotView(string titre, string description)
    {
        InitializeComponent();
        Titre.Text = titre;
        Description.Text = description;
    }
}
