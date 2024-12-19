using FundHopeBLL.Campaign;
using FundHopeBLL.PaymentStrategy;
using FundHopeDAL.PaymentStrategy;
using FundHopeShared.Campaign;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

public class CampaignPaymentModel : PageModel
{
    private readonly ICampaignService _campaignService;
    private readonly IPaymentRepository _paymentRepository;
    private readonly PaymentProcessor _paymentProcessor;

    [BindProperty]
    public decimal DonationAmount { get; set; }

    [BindProperty]
    public string PaymentMethod { get; set; }

    [BindProperty]
    public string CardNumber { get; set; }

    [BindProperty]
    public string ExpirationDate { get; set; }

    public BaseCampaign Campaign { get; private set; }
    public IEnumerable<string> PaymentMethods { get; private set; }

    public CampaignPaymentModel(
        ICampaignService campaignService,
        IPaymentRepository paymentRepository,
        PaymentProcessor paymentProcessor)
    {
        _campaignService = campaignService;
        _paymentRepository = paymentRepository;
        _paymentProcessor = paymentProcessor;
    }

    public IActionResult OnGet(int id)
    {
        Campaign = _campaignService.GetCampaignById(id);
        if (Campaign == null)
        {
            TempData["ErrorMessage"] = "The campaign could not be found. Please check the campaign details or contact support.";
            return RedirectToPage("/Campaigns");
        }

        PaymentMethods = new List<string> { "CreditCard", "PayPal" };
        return Page();
    }

    public IActionResult OnPostDonate(int campaignId)
    {
        // error handling
        if (DonationAmount <= 0)
        {
            ModelState.AddModelError("DonationAmount", "Donation amount must be a positive value.");
            return Page();
        }

        if (string.IsNullOrEmpty(PaymentMethod))
        {
            ModelState.AddModelError("PaymentMethod", "Please select a valid payment method.");
            return Page();
        }

        // handle credit card payment method
        IPaymentStrategy paymentStrategy;
        try
        {
            if (PaymentMethod == "CreditCard")
            {
                paymentStrategy = new CreditCardPaymentStrategy(CardNumber, ExpirationDate);
            }
            else
            {
                // Custom error message for unsupported payment methods
                TempData["ErrorMessage"] = "The selected payment method is not supported yet.";
                return RedirectToPage();
            }
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("PaymentMethod", $"Payment method error: {ex.Message}");
            return Page();
        }

        // Get the userId from session
        int? userId = HttpContext.Session.GetInt32("UserId");

        if (userId == null)
        {
            ModelState.AddModelError("", "You must be logged in to donate.");
            return Page();
        }

        try
        {
            _paymentProcessor.SetPaymentStrategy(paymentStrategy);
            _paymentProcessor.ProcessDonation(DonationAmount, campaignId, userId.Value);

            // details to show on success page
            var campaign = _campaignService.GetCampaignById(campaignId);
            if (campaign != null)
            {
                HttpContext.Session.SetString("DonationAmount", DonationAmount.ToString());
                HttpContext.Session.SetString("CampaignName", campaign.Title);
                HttpContext.Session.SetString("CreatorName", campaign.UserName); 
            }

            // redirect to the DonationSuccess page
            return RedirectToPage("DonationSuccess");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"An error occurred while processing your donation: {ex.Message}");
            return Page();
        }
    }


}