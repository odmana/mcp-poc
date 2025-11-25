using DotLiquid;

Console.WriteLine("=== DotLiquid HTML Escaping Test ===\n");

// Test 1: Basic HTML rendering with default behavior
var template1 = Template.Parse("Hello {{ name }}!");
var data1 = Hash.FromAnonymousObject(new { name = "<script>alert('XSS')</script>" });
var result1 = template1.Render(data1);
Console.WriteLine("Test 1 - Default rendering:");
Console.WriteLine($"Input: <script>alert('XSS')</script>");
Console.WriteLine($"Output: {result1}");
Console.WriteLine($"Is HTML escaped? {result1.Contains("<") == false}\n");

// Test 2: Test with various HTML elements
var template2 = Template.Parse("Content: {{ content }}");
var data2 = Hash.FromAnonymousObject(new { content = "<h1>Header</h1><p>Paragraph</p>" });
var result2 = template2.Render(data2);
Console.WriteLine("Test 2 - HTML elements:");
Console.WriteLine($"Input: <h1>Header</h1><p>Paragraph</p>");
Console.WriteLine($"Output: {result2}");
Console.WriteLine($"Is HTML escaped? {result2.Contains("<") == false}\n");

// Test 3: Test with special characters
var template3 = Template.Parse("Message: {{ message }}");
var data3 = Hash.FromAnonymousObject(new { message = "< > & \" '" });
var result3 = template3.Render(data3);
Console.WriteLine("Test 3 - Special characters:");
Console.WriteLine($"Input: < > & \" '");
Console.WriteLine($"Output: {result3}");
Console.WriteLine($"Contains raw characters? {result3.Contains("<") && result3.Contains(">")}\n");

// Test 4: Demonstrate basic DotLiquid functionality
Console.WriteLine("=== Additional DotLiquid Examples ===\n");

var template4 = Template.Parse("Hello {{ user.name }}, you have {{ user.messages }} messages.");
var data4 = Hash.FromAnonymousObject(new { user = new { name = "John", messages = 5 } });
var result4 = template4.Render(data4);
Console.WriteLine("Test 4 - Object properties:");
Console.WriteLine($"Template: Hello {{{{ user.name }}}}, you have {{{{ user.messages }}}} messages.");
Console.WriteLine($"Output: {result4}\n");

// Test 5: Loops
var template5 = Template.Parse("Items: {% for item in items %}{{ item.name }} {% endfor %}");
var data5 = Hash.FromAnonymousObject(new {
    items = new[] {
        new { name = "Apple" },
        new { name = "Banana" },
        new { name = "Cherry" }
    }
});
var result5 = template5.Render(data5);
Console.WriteLine("Test 5 - Loops:");
Console.WriteLine($"Template: Items: {{% for item in items %}}{{{{ item.name }}}} {{% endfor %}}");
Console.WriteLine($"Output: {result5}\n");

// Test 6: Conditionals
var template6 = Template.Parse("{% if user.admin %}Admin User{% else %}Regular User{% endif %}");
var data6a = Hash.FromAnonymousObject(new { user = new { admin = true } });
var data6b = Hash.FromAnonymousObject(new { user = new { admin = false } });
Console.WriteLine("Test 6 - Conditionals:");
Console.WriteLine($"Template: {{% if user.admin %}}Admin User{{% else %}}Regular User{{% endif %}}");
Console.WriteLine($"Admin=true: {template6.Render(data6a)}");
Console.WriteLine($"Admin=false: {template6.Render(data6b)}\n");

Console.WriteLine("=== Summary ===");
Console.WriteLine("DotLiquid does NOT escape HTML by default.");
Console.WriteLine("HTML content is rendered as-is, which could pose XSS risks.");
Console.WriteLine("Consider using filters or post-processing if you need HTML escaping.");
