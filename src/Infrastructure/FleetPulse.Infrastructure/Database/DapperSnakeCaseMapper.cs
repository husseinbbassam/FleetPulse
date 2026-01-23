using Dapper;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace FleetPulse.Infrastructure.Database;

public static class DapperSnakeCaseMapper
{
    public static void Configure()
    {
        SqlMapper.SetTypeMap(
            typeof(FleetPulse.Shared.Models.Vehicle),
            new CustomPropertyTypeMap(typeof(FleetPulse.Shared.Models.Vehicle), SelectProperty!)
        );

        SqlMapper.SetTypeMap(
            typeof(FleetPulse.Shared.Models.VehicleTelemetry),
            new CustomPropertyTypeMap(typeof(FleetPulse.Shared.Models.VehicleTelemetry), SelectProperty!)
        );
    }

    private static PropertyInfo? SelectProperty(Type type, string columnName)
    {
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        
        // First try to find property with [Column] attribute matching the column name
        var propertyWithAttribute = properties.FirstOrDefault(p =>
        {
            var columnAttr = p.GetCustomAttribute<ColumnAttribute>();
            return columnAttr != null && columnAttr.Name.Equals(columnName, StringComparison.OrdinalIgnoreCase);
        });

        if (propertyWithAttribute != null)
            return propertyWithAttribute;

        // Convert snake_case to PascalCase
        var pascalCase = ConvertSnakeCaseToPascalCase(columnName);
        
        return properties.FirstOrDefault(p =>
            p.Name.Equals(pascalCase, StringComparison.OrdinalIgnoreCase));
    }

    private static string ConvertSnakeCaseToPascalCase(string snakeCase)
    {
        if (string.IsNullOrEmpty(snakeCase))
            return snakeCase;
            
        var parts = snakeCase.Split('_');
        return string.Join("", parts.Select(part =>
            part.Length > 0 ? char.ToUpperInvariant(part[0]) + part.Substring(1).ToLowerInvariant() : ""));
    }
}
