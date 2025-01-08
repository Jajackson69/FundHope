using FundHopeBLL.Campaign;
using FundHopeBLL.PaymentStrategy;
using FundHopeDAL.PaymentStrategy;
using FundHopeShared.Campaign;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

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

    [BindProperty]
    public string PayPalEmail { get; set; }

    public BaseCampaign Campaign { get; private set; }
    public IEnumerable<string> PaymentMethods { get; private set; }
    public string PaymentMessage { get; private set; }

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
        // Validate donation amount
        if (DonationAmount <= 0)
        {
            ModelState.AddModelError("DonationAmount", "Donation amount must be a positive value.");
            return Page();
        }

        // Validate payment method
        if (string.IsNullOrEmpty(PaymentMethod))
        {
            ModelState.AddModelError("PaymentMethod", "Please select a valid payment method.");
            return Page();
        }

        // Initialize the payment strategy
        IPaymentStrategy paymentStrategy;
        try
        {
            if (PaymentMethod == "CreditCard")
            {
                if (string.IsNullOrWhiteSpace(CardNumber) || string.IsNullOrWhiteSpace(ExpirationDate))
                {
                    ModelState.AddModelError("PaymentMethod", "Credit card details are required.");
                    return Page();
                }

                paymentStrategy = new CreditCardPaymentStrategy(CardNumber, ExpirationDate);
            }
            else if (PaymentMethod == "PayPal")
            {
                if (string.IsNullOrWhiteSpace(PayPalEmail))
                {
                    ModelState.AddModelError("PaymentMethod", "PayPal email is required.");
                    return Page();
                }

                paymentStrategy = new PayPalPaymentStrategy(PayPalEmail);
            }
            else
            {
                TempData["ErrorMessage"] = "The selected payment method is not supported.";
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
            // Set the payment strategy and process the donation
            _paymentProcessor.SetPaymentStrategy(paymentStrategy);
            string paymentMessage = _paymentProcessor.ProcessDonation(DonationAmount, campaignId, userId.Value);

            // Display success message
            TempData["DonationSuccess"] = paymentMessage;

            // Redirect to a success page or stay on the same page
            return RedirectToPage();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"An error occurred while processing your donation: {ex.Message}");
            return Page();
        }
    }

}
