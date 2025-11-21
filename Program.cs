// Array of subscription names
string[] subscriptions = { "Netflix", "Spotify", "Disney+", "Hulu", "Amazon Prime" };

Console.WriteLine("Subscription Statuses:");

for (int i = 0; i < subscriptions.Length; i++)
{
    // Get current subscription
    string subscription = subscriptions[i];
    string statusMessage = "";

    // Use a switch statement to determine status based on subscription name
    switch (subscription)
    {
        case "Netflix":
            statusMessage = "Expires in 5 days. Renew soon!";
            break;
        case "Spotify":
            statusMessage = "Expires tomorrow! Hurry!";
            break;
        case "Disney+":
            statusMessage = "Active for a while. No rush.";
            break;
        case "Hulu":
            statusMessage = "Expired. Please renew.";
            break;
        case "Amazon Prime":
            statusMessage = "Expires in 2 days. Small discount available!";
            break;
        default:
            statusMessage = "Unknown subscription status.";
            break;
    }

    // Display the subscription and its status
    Console.WriteLine($"Subscription #{i + 1}: {subscription} → {statusMessage}");
}

Console.WriteLine("\nAll subscriptions checked!");
