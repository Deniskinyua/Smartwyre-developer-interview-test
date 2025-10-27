namespace Smartwyre.DeveloperTest.Types;

public class CalculateRebateResult
{
    public bool Success { get; set; }
    //Needed when displaying a error message during calculation. 
    public string? ErrorMessage { get; set; }
    //When successful, the result will show the amount
    public decimal Amount { get; set; }
}
