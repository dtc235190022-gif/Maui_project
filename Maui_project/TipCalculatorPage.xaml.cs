

namespace Maui_project;

public partial class TipCalculatorPage : ContentPage
{
    public TipCalculatorPage()
    {
        InitializeComponent();

        double savedTipPercent = Preferences.Default.Get("SavedTipPercent", 15.0);
        tipPercentSlider.Value = savedTipPercent;
        tipPercent.Text = savedTipPercent + "%";

        billInput.TextChanged += (s, e) => CalculateTip(false, false);
        tipPercentSlider.ValueChanged += (s, e) =>
        {
            double pct = Math.Round(e.NewValue);
            tipPercent.Text = pct + "%";
            CalculateTip(false, false);
            Preferences.Default.Set("SavedTipPercent", pct);
        };
        roundDown.Clicked += (s, e) => CalculateTip(false, true);
        roundUp.Clicked += (s, e) => CalculateTip(true, false);
    }

    private void CalculateTip(bool roundUp, bool roundDown)
    {
        if (double.TryParse(billInput.Text, out double amount) && amount > 0)
        {
            double pct = Math.Round(tipPercentSlider.Value);
            double tip = Math.Round(amount * (pct / 100.0), 2);
            double final = amount + tip;

            if (roundUp)
            {
                final = Math.Ceiling(final);
                tip = final - amount;
            }
            else if (roundDown)
            {
                final = Math.Floor(final);
                tip = final - amount;
            }

            tipOutput.Text = tip.ToString("C");
            totalOutput.Text = final.ToString("C");
        }
        else
        {
            tipOutput.Text = "0.00";
            totalOutput.Text = "0.00";
        }
    }

    void OnNormalTip(object sender, EventArgs e)
    {
        tipPercentSlider.Value = 15;
    }

    void OnGenerousTip(object sender, EventArgs e)
    {
        tipPercentSlider.Value = 20;
    }
}