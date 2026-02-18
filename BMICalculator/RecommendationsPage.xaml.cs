using System.Threading.Tasks;

namespace BMICalculator;

public partial class RecommendationsPage : ContentPage
{
	public RecommendationsPage(string recommendation)
	{
		InitializeComponent();

        lblRecommendation.Text = recommendation;
    }

    private async void btnResultsNav_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void btnInputsNav_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}