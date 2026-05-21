namespace BMICalculator;

public enum BMIstate
{
    Normal, OverWeighed, UnderWeighted
}
public partial class BMIResault : ContentPage
{
    public BMIResault(double BMIRes)
    {
        InitializeComponent();
        BMILabel.Text = BMIRes.ToString("F1");

        var bmi = GetStateByBMInumber(BMIRes);

        BMIstateText.Text = GetBmiResualtState(bmi);
        ImgState.Source = bmi switch
        {
            BMIstate.OverWeighed => "icons8_fat_cop_512px.png",
            BMIstate.Normal => "icons8_track_and_field_512px.png",
            _ => "icons8_man_512px.png"
        };

    }
    private BMIstate GetStateByBMInumber(double bmi)
    {
        switch (bmi)
        {
            case >= 25:
                return BMIstate.OverWeighed;
            case > 18.5:
                return BMIstate.Normal; ;
            default:
                return BMIstate.UnderWeighted;
        }
    }
    private string GetBmiResualtState(BMIstate state)
    {
        switch (state)
        {
            case BMIstate.OverWeighed:
                return "Over Weighted";
            case BMIstate.Normal:
                return "Normal";
            default:
                return "Under Weighted";
        }
    }
}