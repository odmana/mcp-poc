# DotLiquid Demo

This console application demonstrates the DotLiquid templating library and specifically tests HTML escaping behavior.

## What It Tests

The application includes several tests to verify how DotLiquid handles HTML content:

1. **XSS Script Test** - Tests if `<script>` tags are escaped
2. **HTML Elements Test** - Tests if standard HTML elements are escaped
3. **Special Characters Test** - Tests characters like `<`, `>`, `&`, `"`, `'`
4. **Object Properties** - Demonstrates accessing nested properties
5. **Loops** - Shows how to iterate over collections
6. **Conditionals** - Demonstrates if/else logic

## Key Finding

**DotLiquid does NOT escape HTML by default.** HTML content is rendered as-is, which means you need to be careful about XSS vulnerabilities when rendering user-provided content.

## Running the Application

```bash
dotnet run
```

## Building the Application

```bash
dotnet build
```

## Expected Output

The application will print test results showing that HTML tags and special characters are passed through without escaping.
