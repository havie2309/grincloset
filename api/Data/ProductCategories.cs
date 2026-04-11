namespace Skinet.Api.Data;

public static class ProductCategories
{
    public const string Clothes = "Clothes";
    public const string Jewlery = "Jewlery";
    public const string KitchenStuff = "Kitchen Stuff";
    public const string Application = "Application";
    public const string School = "School";
    public const string Other = "Other";

    public static readonly string[] All =
    [
        Clothes,
        Jewlery,
        KitchenStuff,
        Application,
        School,
        Other
    ];

    public static string Normalize(string? category)
    {
        if (string.IsNullOrWhiteSpace(category))
            return Other;

        return category.Trim() switch
        {
            Clothes or "Uniform Essentials" or "Everyday Layers" or "Outerwear" => Clothes,
            Jewlery or "Jewelry" or "Jewelrys" or "Accessories" => Jewlery,
            KitchenStuff or "Kitchen Appliances" => KitchenStuff,
            Application or "Appliance" or "Appliances" or "Applications" => Application,
            School or "School Stuff" or "Books" => School,
            Other or "Bags & Shoes" => Other,
            _ => Other
        };
    }

    public static string[] GetMatchingValues(string? category) => Normalize(category) switch
    {
        Clothes => [Clothes, "Uniform Essentials", "Everyday Layers", "Outerwear"],
        Jewlery => [Jewlery, "Jewelry", "Jewelrys", "Accessories"],
        KitchenStuff => [KitchenStuff, "Kitchen Appliances"],
        Application => [Application, "Appliance", "Appliances", "Applications"],
        School => [School, "School Stuff", "Books"],
        _ => [Other, "Bags & Shoes"]
    };
}
