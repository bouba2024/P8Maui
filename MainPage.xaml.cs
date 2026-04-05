using P8Maui.Models;

namespace P8Maui;

public partial class MainPage : ContentPage
{
    private Person _personne;

    public MainPage()
    {
        InitializeComponent();
        _personne = new Person { Nom = "EL HADJI ABABACAR SENE", Age = 40 };
        BindingContext = _personne;
    }

    private void OnAfficherClicked(object sender, EventArgs e)
    {
        EventMessageLabel.Text = $"Bouton cliqué ! Nom : {_personne.Nom}, Âge : {_personne.Age}";
    }
}