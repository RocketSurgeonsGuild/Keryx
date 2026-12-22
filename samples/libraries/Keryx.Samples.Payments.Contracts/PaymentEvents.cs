namespace Keryx.Samples.Payments.Contracts;

/// <summary>The payment service took a payment for an order.</summary>
public sealed record PaymentReceived(int OrderNumber, decimal Amount);

/// <summary>The payment service's provider refused a payment.</summary>
public sealed record PaymentRefused(int OrderNumber, string Reason);
