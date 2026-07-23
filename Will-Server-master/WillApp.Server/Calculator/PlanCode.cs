namespace WillApp.Server.Calculator;

// Ordinal order matches the workbook's PlanType named range (Data!C5:C12) and the Calculator!C4
// dropdown, top to bottom.
public enum PlanCode
{
    Coreplan = 0,
    FeeplanClassic = 1,
    Bronze = 2,
    Silver = 3,
    Gold = 4,
    Platinum = 5,
    Diamond = 6,
    Unlimited = 7
}
