namespace Skinet.Api.Data;

public static class ProductCategories
{
    public const string Clothes = "Clothes";
    public const string Bags = "Bags";
    public const string Appliances = "Appliances";
    public const string Jewlery = "Jewlery";
    public const string KitchenStuff = "Kitchen Stuff";
    public const string School = "School";
    public const string Other = "Other";

    public static readonly string[] All =
    [
        Clothes,
        Bags,
        School,
        KitchenStuff,
        Appliances,
        Jewlery,
        Other
    ];

    public static string Normalize(string? category)
    {
        if (string.IsNullOrWhiteSpace(category))
            return Other;

        return category.Trim() switch
        {
            Clothes or "Uniform Essentials" or "Everyday Layers" or "Outerwear" or "Shoes" => Clothes,
            Bags or "Bag" or "Backpack" or "Backpacks" or "Tote" or "Totes" or "Drawstring Bag" or "Bags & Shoes" => Bags,
            Jewlery or "Jewelry" or "Jewelrys" or "Accessories" => Jewlery,
            KitchenStuff or "Kitchen Appliances" => KitchenStuff,
            Appliances or "Application" or "Appliance" or "Applications" or "Electronics" => Appliances,
            School or "School Stuff" or "School Supplies" or "Books" => School,
            Other => Other,
            _ => Other
        };
    }

    public static string[] GetMatchingValues(string? category) => Normalize(category) switch
    {
        Clothes => [Clothes, "Uniform Essentials", "Everyday Layers", "Outerwear"],
        Bags => [Bags, "Bag", "Backpack", "Backpacks", "Tote", "Totes", "Drawstring Bag", "Bags & Shoes"],
        Jewlery => [Jewlery, "Jewelry", "Jewelrys", "Accessories"],
        KitchenStuff => [KitchenStuff, "Kitchen Appliances"],
        Appliances => [Appliances, "Application", "Appliance", "Applications", "Electronics"],
        School => [School, "School Stuff", "School Supplies", "Books"],
        _ => [Other]
    };
}
