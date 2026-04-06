namespace Bookshelf.Validations;

[AttributeUsage((AttributeTargets.Class | AttributeTargets.Method), AllowMultiple = true)]
public class RequireCountryAttribute : Attribute
{
    public HashSet<string> ValidCountries { get; set; } = new();
    
    public RequireCountryAttribute(params string[] validCountries)
    {
        ValidCountries.UnionWith(validCountries.Select(country => country.ToUpper()));
    }
}