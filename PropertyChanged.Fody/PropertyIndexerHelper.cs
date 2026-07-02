using Mono.Cecil;

public static class PropertyIndexerHelper
{
    const string IndexerNameSuffix = "[]";

    public static string GetPropertyName(this PropertyDefinition property)
    {
        var propertyName = property.HasParameters ? property.Name + IndexerNameSuffix : property.Name;
        return propertyName;
    }
}
