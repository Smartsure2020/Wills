namespace WillApp.Server.Calculator.Excel;

// The ONLY double boundary in the estate calculator (Gate 5B2C non-negotiable boundary #5).
// Reproduces Excel's PV(rate, nper, pmt, fv, type) for Data!I53 (Calculator!F50, trust admin
// fees). Math.Pow has no decimal overload, and the workbook's discount rate is genuinely
// negative (Data!I50 = -0.021143604168843876 -- see RECOVERY_GATE5B2C_HANDOFF/05, quirk Q3), so
// this function must not "fix" the sign or guard against it. decimal is converted to double at
// entry and the result is converted back to decimal (rounded to 2dp, matching the workbook's
// "R"#,##0.00 display format) at exit. No other part of the engine uses double.
public static class ExcelPv
{
    public static decimal Pv(decimal rate, decimal nper, decimal pmt, decimal fv, int type)
    {
        double r = (double)rate;
        double n = (double)nper;
        double p = (double)pmt;
        double v = (double)fv;

        double pv;
        if (r == 0.0)
        {
            pv = -(p * n) - v;
        }
        else
        {
            double factor = Math.Pow(1 + r, -n);
            double annuity = (1 - factor) / r;
            if (type == 1) annuity *= (1 + r);
            pv = -p * annuity - v * factor;
        }

        return Math.Round((decimal)pv, 2, MidpointRounding.AwayFromZero);
    }
}
