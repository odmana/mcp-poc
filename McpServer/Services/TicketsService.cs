using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;

namespace McpServer.Services;

public class TicketsService
{
    private readonly HttpClient httpClient;
    private readonly IConfiguration configuration;

    public TicketsService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        httpClient = httpClientFactory.CreateClient();
        this.configuration = configuration;
    }

    public async Task<DetailedTicketsGet?> GetDetailedTickets(Guid eventId)
    {
        var response = await HttpClient().GetAsync(
            $"https://development-studioapi.oztix.com.au/api/events/{eventId}/tickets/detailed");

        if (!response.IsSuccessStatusCode) return null;
        var detailedTickets = await response.Content.ReadFromJsonAsync(TicketsContext.Default.DetailedTicketsGet);
        return detailedTickets;
    }

    public async Task UpdateTicketPrice(Guid eventId, Guid ticketTypeId, decimal price)
    {
        var request = await CreateDetailedTicketsPost(eventId);
        request.Current.TicketTypes = request.Current.TicketTypes
            .Select(x => x.Id != ticketTypeId
                ? x
                : x with { Price = price })
            .ToList();

        var response = await HttpClient()
            .PostAsJsonAsync($"https://development-studioapi.oztix.com.au/api/events/{eventId}/tickets", request);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Failed to update ticket price: {error}");
        }
    }

    public async Task UpdateTicketOnSaleDates(Guid eventId, Guid ticketTypeId, DateTimeOffset startDate,
        DateTimeOffset endDate)
    {
        var request = await CreateDetailedTicketsPost(eventId);
        request.Current.TicketTypes = request.Current.TicketTypes
            .Select(x => x.Id != ticketTypeId
                ? x
                : x with { OnSale = new DateRange { StartDate = startDate, EndDate = endDate } })
            .ToList();

        var response = await HttpClient()
            .PostAsJsonAsync($"https://development-studioapi.oztix.com.au/api/events/{eventId}/tickets", request);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Failed to update ticket on sale dates: {error}");
        }
    }

    private async Task<DetailedTicketsPost> CreateDetailedTicketsPost(Guid eventId)
    {
        var tickets = await GetDetailedTickets(eventId);
        return new DetailedTicketsPost
        {
            EventId = tickets.Event.EventId,
            Initial = new()
            {
                EventStartTime = tickets.Event.StartDate,
                EventEndTime = tickets.Event.StartDate,
                VenueTimezone = tickets.Event.VenueTimezone,
                TicketPools = tickets.TicketPools,
                TicketTypes = tickets.TicketTypes,
                TicketConfigurations = tickets.TicketConfigurations,
            },
            Current = new()
            {
                EventStartTime = tickets.Event.StartDate,
                EventEndTime = tickets.Event.StartDate,
                VenueTimezone = tickets.Event.VenueTimezone,
                TicketPools = tickets.TicketPools,
                TicketTypes = tickets.TicketTypes,
                TicketConfigurations = tickets.TicketConfigurations,
            }
        };
    }

    private HttpClient HttpClient()
    {
        httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", GetBearerToken());
        httpClient.DefaultRequestHeaders.Accept.Add(
            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        httpClient.DefaultRequestHeaders.UserAgent.Add(
            new System.Net.Http.Headers.ProductInfoHeaderValue("McpServer", "1.0"));

        return httpClient;
    }

    private string GetBearerToken()
    {
        return configuration.GetValue<string>("ApiSettings:TicketsService:BearerToken");
    }
}

#region Types

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(DetailedTicketsGet))]
[JsonSerializable(typeof(DetailedTicketsPost))]
internal sealed partial class TicketsContext : JsonSerializerContext
{
}

public class DetailedTicketsGet
{
    public EventConfiguration Event { get; set; }
    public List<TicketConfiguration> TicketConfigurations { get; set; }
    public List<TicketPool> TicketPools { get; set; }
    public List<TicketType> TicketTypes { get; set; }
}

public class DetailedTicketsPost
{
    public Guid EventId { get; set; }
    public EventRequest Initial { get; set; }
    public EventRequest Current { get; set; }
}

public class EventConfiguration
{
    public Guid EventId { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset? EndDate { get; set; }
    public string VenueTimezone { get; set; }
    public bool IsLive { get; set; }
    public DateTimeOffset DefaultTicketOffSaleDate { get; set; }
    public DateTimeOffset DefaultTicketOffDisplayDate { get; set; }
}

public class EventRequest
{
    public DateTimeOffset EventStartTime { get; set; }
    public DateTimeOffset? EventEndTime { get; set; }
    public List<TicketPool> TicketPools { get; set; }
    public List<TicketType> TicketTypes { get; set; }
    public List<TicketConfiguration> TicketConfigurations { get; set; }
    public string VenueTimezone { get; set; }
}

public class TicketPool
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public int Order { get; set; }
    public int Holds { get; set; }
    public bool IsReadOnly { get; set; }
    public string Name { get; set; }
    public int Quantity { get; set; }
}

public record TicketType
{
    public Guid Id { get; set; }
    public DateRange OnDisplay { get; set; }
    public DateRange OnSale { get; set; }
    public Guid EventId { get; set; }
    public DateTimeOffset EventStartDate { get; set; }
    public DateTimeOffset? EventEndDate { get; set; }
    public bool CanCreateAnAccessCode { get; set; }
    public List<Charge> Charges { get; set; }
    public DateTimeOffset? FullyReservedAt { get; set; }
    public string VenueTimezone { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public Guid? ActivatedByTicketTypeId { get; set; }
    public int SalesChannel { get; set; }
    public int Order { get; set; }
    public bool RequiresAnAccessCode { get; set; }
    public string NewAccessCode { get; set; }
    public int MinimumTicketsPerOrder { get; set; }
    public int MaximumTicketsPerOrder { get; set; }
    public List<string> RequiresAnyOfTheseInventoriesToBeSelected { get; set; }
    public bool HideQRCode { get; set; }
    public string Header { get; set; }
    public bool ShowAfterInitialSelection { get; set; }
    public int OnDisplayType { get; set; }
    public int OnSaleType { get; set; }
}

public class DateRange
{
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
}

public class Charge
{
    public Guid? TicketTypeId { get; set; }
    public int ChargeLocation { get; set; }
    public int RoundFactor { get; set; }
    public int ChargeType { get; set; }
    public List<ChargeBracket> ChargeBrackets { get; set; }
    public int ChargeLevel { get; set; }
    public int SalesChannel { get; set; }
}

public class ChargeBracket
{
    public decimal MinimumAmount { get; set; }
    public decimal Amount { get; set; }
}

public class TicketConfiguration
{
    public Guid Id { get; set; }
    public Guid TicketTypeId { get; set; }
    public Guid EventId { get; set; }
    public int Order { get; set; }
    public Guid TicketPoolId { get; set; }
    public int Quantity { get; set; }
}

#endregion