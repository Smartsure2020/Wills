namespace WillApp.Server.Calculator.LineItems;

// Life cover rows (Calculator!J17, J19). RECOVERY_GATE5B2C_HANDOFF/03 § Plan/needs column, bottom.
public static class LifeCoverRules
{
    // Calculator!J17 (manifest #44 VISIBLE_OUTPUT) =
    //   H41+H42+H43 + E52+E53+E54+E55+E56+E57 + E59+E60
    // H44 (medical aid) is deliberately excluded (quirk Q1). E58 is a blank section-header row,
    // omitted from the sum by the workbook author -- Excel treats it as 0 regardless, so the
    // engine's E53..E57 range is equivalent (quirk Q8).
    public static decimal LifeCoverNeed(
        decimal h41, decimal h42, decimal h43,
        decimal outstandingBond,
        decimal homeLoans, decimal carFinancing, decimal shortTermLoans, decimal creditCard, decimal clothingAccounts,
        decimal estateDuty, decimal capitalGainsTax)
        => (h41 + h42 + h43)
           + (outstandingBond + homeLoans + carFinancing + shortTermLoans + creditCard + clothingAccounts)
           + (estateDuty + capitalGainsTax);

    // Calculator!J19 = J18-J17
    public static decimal LifeCoverDifference(decimal existingLifeCover, decimal lifeCoverNeed) => existingLifeCover - lifeCoverNeed;
}
