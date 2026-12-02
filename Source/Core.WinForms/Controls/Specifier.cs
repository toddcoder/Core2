namespace Core.WinForms.Controls;

public abstract record Specifier
{
   public sealed record ItemColor(Color Color) : Specifier;

   public sealed record ItemInt(int Value) : Specifier;

   public sealed record ItemFloat(float Value) : Specifier;

   public sealed record ItemString(string Value) : Specifier;
}