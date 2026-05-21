namespace BMICalculator;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

    private void TapMale_Tapped(object sender, TappedEventArgs e)
    {
        MaleBorder.Stroke = Colors.Purple;
        FemaleBorder.Stroke = Colors.LightGray;
        Console.WriteLine("Man Tapped");
    }

    private void TapFemale_Tapped(object sender, TappedEventArgs e)
    {
        MaleBorder.Stroke = Colors.LightGray;
        FemaleBorder.Stroke = Colors.Purple;
        Console.WriteLine("Female Tapped");
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        Console.WriteLine("Button Clicked");

        var height = double.Parse(Lbl_Height.Text);
        var weight = double.Parse(Lbl_Weight.Text);

        var bmi = (weight / height / height) * 10000;
      //  await DisplayAlertAsync("BMI", $"Your BMI is {bmi.ToString()} !","Close");

       await Navigation.PushAsync(new BMIResault(bmi));
    }
}