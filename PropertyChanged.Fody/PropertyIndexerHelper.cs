using Mono.Cecil;

public static class PropertyIndexerHelper
{
    const string IndexerNameSuffix = "[]";

    public static string GetPropertyName(this PropertyDefinition property)
    {
        var propertyName = property.IsIndexer() ? property.Name + IndexerNameSuffix : property.Name;
        return propertyName;
    }

    public static bool IsIndexer(this PropertyDefinition property)
    {
        return property.HasParameters;
    }
}
