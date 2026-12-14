using System.Text;

string str = "hello  ";

str += "bla  ";
str += "bla  ";
str += "bla  ";
str += "bla  ";
str += "bla  ";
str += "bla  ";
str += "bla  ";
str += "bla  ";
str += "bla  ";
Console.WriteLine(str);

StringBuilder builder = new StringBuilder();
Console.WriteLine($"size: {builder.Length}");
Console.WriteLine($"size: {builder.Capacity}");

builder.Append("hi");
builder.Append("bla bl");
builder.Append("bla bl");
builder.Append("bla bl");
builder.Append("bla bl");
builder.Append("bla bl");

Console.WriteLine(builder);