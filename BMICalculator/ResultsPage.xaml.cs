using System.Threading.Tasks;

namespace BMICalculator;

public partial class ResultsPage : ContentPage
{
	string recommendation;
	public ResultsPage(double bmi, string category, string recommendation, string gender)
	{
		InitializeComponent();

		lblGender.Text = $"Gender: {gender}";
		lblBMI.Text = $"BMI: {bmi:F1}";
        lblCategory.Text = $"Category: {category}";

		this.recommendation = recommendation;
	}

    private async void btnInputsNav_Clicked(object sender, EventArgs e)
    {
		await Navigation.PopAsync();
    }

    private async void btnRecommendationsNav_Clicked(object sender, EventArgs e)
    {
		await Navigation.PushAsync(new RecommendationsPage(recommendation));
    }
}