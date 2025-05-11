using System.ComponentModel;
using System.Text.Json;
using McpServer.Services;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class TicketsTools
{
    [McpServerTool, Description("Get detailed ticket information for an event.")]
    public static async Task<string> GetDetailedTickets(
        TicketsService ticketsService,
        [Description("The ID of the event")] Guid eventId)
    {
        var detailedTickets = await ticketsService.GetDetailedTickets(eventId);
        return JsonSerializer.Serialize(detailedTickets);
    }
    
    [McpServerTool, Description("Update the price of a ticket type.")]
    public static async Task<string> UpdateTicketPrice(
        TicketsService ticketsService,
        [Description("The ID of the event")] Guid eventId,
        [Description("The ID of the ticket type")] Guid ticketTypeId,
        [Description("The new price for the ticket type")] decimal price)
    {
        await ticketsService.UpdateTicketPrice(eventId, ticketTypeId, price);
        return "Ticket price updated successfully.";
    }
    
    [McpServerTool, Description("Update the on-sale dates of a ticket type.")]
    public static async Task<string> UpdateTicketOnSaleDates(
        TicketsService ticketsService,
        [Description("The ID of the event")] Guid eventId,
        [Description("The ID of the ticket type")] Guid ticketTypeId,
        [Description("The new start date for the ticket sales")] DateTimeOffset startDate,
        [Description("The new end date for the ticket sales")] DateTimeOffset endDate)
    {
        await ticketsService.UpdateTicketOnSaleDates(eventId, ticketTypeId, startDate, endDate);
        return "Ticket on-sale dates updated successfully.";
    }
}
