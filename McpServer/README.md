# Model Context Protocol (MCP) Server

This is a .NET C# implementation of a Model Context Protocol (MCP) server. The MCP protocol enables Large Language Models (LLMs) to call functions/tools through a standardized interface.

## Features

- Implements the Model Context Protocol for enabling LLMs to call server-side functions
- Provides tools for ticket management:
  - Getting detailed ticket information for events
  - Updating ticket prices
  - Updating ticket on-sale dates
- Communicates with external ticketing APIs

## Prerequisites

- .NET SDK
- API bearer token for the ticketing service

## Getting Started

1. Clone the repository
2. Configure your API bearer token in appsettings.json:
```json
{
  "ApiSettings": {
    "TicketsService": {
      "BearerToken": "your-bearer-token-here"
    }
  }
}
```
3. Run the application:
```bash
dotnet run
```

The MCP server communicates through standard input/output, making it suitable for integration with LLM providers.

## Testing with MCP Inspector

You can test the MCP server using the mcp-inspector tool from npm:

1. Install the mcp-inspector globally:
```bash
npm install -g @model-context-protocol/mcp-inspector
```

2. Run the MCP server in one terminal window:
```bash
dotnet run
```

3. In another terminal window, use the mcp-inspector to connect to your MCP server:
```bash
mcp-inspector connect --command "dotnet run --project /path/to/McpServer"
```

4. The inspector will provide a UI for testing your MCP tools and viewing their responses.

## Available Tools

### Tickets Management

- `GetDetailedTickets` - Retrieves detailed ticket information for an event
- `UpdateTicketPrice` - Updates the price of a specific ticket type
- `UpdateTicketOnSaleDates` - Updates the on-sale start and end dates for a ticket type

## Implementation Details

The server is built using .NET and communicates with the ticketing API at `development-studioapi.oztix.com.au`. It uses standard input/output for communication with LLM systems as configured in the `Program.cs` file.

## Security Considerations

For production environments:
- Use proper authentication and authorization
- Store the API bearer token securely
- Consider implementing additional security measures based on your deployment environment 