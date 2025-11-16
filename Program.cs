using System;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<IPaymentProvider>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    return config["PaymentProvider"] == "Stripe"
        ? new StripePayment() : new PayPalPayment() ;
});

var app = builder.Build();

app.MapGet("/pay/{amount}", (decimal amount, IPaymentProvider PV) =>
{
    var response = PV.pay(amount);
    return Results.Ok(response);
});

app.Run();
public interface IPaymentProvider
{
    string pay(decimal amount);
}

public class StripePayment : IPaymentProvider
{
    public string pay(decimal amount)
        => $"Paid {amount} using Stripe";
    
}

public class PayPalPayment : IPaymentProvider
{
    public string pay(decimal amount)
        => $"Paid {amount} using PayPal";
    
}