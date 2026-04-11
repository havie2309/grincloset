using Skinet.Api.Models;

namespace Skinet.Api.Data;

public static class CatalogData
{
    public static readonly Product[] Products =
    {
        // ── Clothes (student-focused) ───────────────────────────────────────────
        new() { Id = 1,  Name = "Red School Polo",            Brand = "Campus Core",        Category = "Clothes",
            Description = "A classic red polo shirt perfect for school uniforms and everyday wear.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1604006852748-903fccbc4019?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 2,  Name = "White Button-Up Shirt",      Brand = "Campus Core",        Category = "Clothes",
            Description = "A crisp white button-up that pairs easily with skirts, trousers, or layered sweaters.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1598033129183-c4f50c736f10?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 3,  Name = "Navy Pleated Skirt",         Brand = "Study Standard",     Category = "Clothes",
            Description = "A neat pleated skirt in navy that fits school dress codes and uniform closets.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1583496661160-fb5886a0aaaa?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 4,  Name = "Khaki Uniform Pants",        Brand = "Study Standard",     Category = "Clothes",
            Description = "Straight-leg khaki pants for everyday school use and simple uniform matching.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1624378439575-d8705ad7ae80?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 5,  Name = "Gray Zip Hoodie",            Brand = "After Class",        Category = "Clothes",
            Description = "A soft zip hoodie for chilly classrooms, bus rides, and after-school programs.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1609873814058-a8928924184a?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 6,  Name = "Maroon Crewneck Sweatshirt", Brand = "After Class",        Category = "Clothes",
            Description = "A warm crewneck sweatshirt in maroon for casual school days and community drives.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1572495641004-28421ae1b5e8?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 7,  Name = "Denim Jacket",               Brand = "Hallway Co",         Category = "Clothes",
            Description = "A sturdy denim jacket that adds an easy extra layer to any school outfit.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1591047139829-d91aecb6caea?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 8,  Name = "Black Jogger Pants",         Brand = "Study Standard",     Category = "Clothes",
            Description = "Comfortable black joggers for school events, casual Fridays, or community closets.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1552902865-b72c031ac5ea?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 9,  Name = "Soft Knit Cardigan",         Brand = "Campus Core",        Category = "Clothes",
            Description = "A lightweight cardigan that layers well over polos and tees in cooler classrooms.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1434389677669-e08b4cac3105?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 10, Name = "Rain Jacket",                Brand = "After Class",        Category = "Clothes",
            Description = "A practical rain jacket for wet weather, bus stops, and early morning drop-offs.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1544923246-77307dd654cb?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 11, Name = "Classic Black Sneakers",     Brand = "Step Up",            Category = "Clothes",
            Description = "Simple black sneakers that work for school uniforms, walking, and everyday use.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 12, Name = "Crew Sock Pack",             Brand = "Campus Core",        Category = "Clothes",
            Description = "Everyday crew socks — easy to donate and useful for every grade level.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1586350977771-b3b0abd50c82?auto=format&fit=crop&w=800&q=80" },

        // ── Bags ────────────────────────────────────────────────────────────────
        new() { Id = 13, Name = "Canvas School Backpack",     Brand = "School Supply Drive",Category = "Bags",
            Description = "A roomy canvas backpack for books, notebooks, and daily school essentials.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 14, Name = "Everyday Carry Tote",        Brand = "School Supply Drive",Category = "Bags",
            Description = "A reusable tote bag great for carrying worksheets, supplies, and classroom projects.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1544816155-12df9643f363?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 15, Name = "Lunch Carry Tote",           Brand = "School Supply Drive",Category = "Bags",
            Description = "A lightweight tote that holds lunch containers, folders, and school extras.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1590874103328-eac38a683ce7?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 16, Name = "Drawstring Gym Bag",         Brand = "After Class",        Category = "Bags",
            Description = "A simple drawstring bag for PE class, practice gear, and after-school sports.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1581605405669-fcdf81165afa?auto=format&fit=crop&w=800&q=80" },

        // ── School ───────────────────────────────────────────────────────────────
        new() { Id = 17, Name = "Spiral Notebook Set",        Brand = "School Supply Drive",Category = "School",
            Description = "A set of lined spiral notebooks for notes, homework, and journaling across subjects.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1501504905252-473c47e087f8?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 18, Name = "Pencil & Pen Pack",          Brand = "School Supply Drive",Category = "School",
            Description = "A mixed pack of pencils and pens to keep any student ready for class.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1513542789411-b6a5d4f31634?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 19, Name = "3-Ring Binder",              Brand = "Study Standard",     Category = "School",
            Description = "A sturdy 3-ring binder for organizing class notes, handouts, and worksheets.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1456513080510-7bf3a84b82f8?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 20, Name = "Scissors & Glue Kit",        Brand = "School Supply Drive",Category = "School",
            Description = "A basic arts-and-crafts kit with scissors and glue sticks for projects and class work.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1503676260728-1c00da094a0b?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 21, Name = "Colored Markers Set",        Brand = "School Supply Drive",Category = "School",
            Description = "Bright washable markers for posters, projects, and creative classwork.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1608755728617-aefab37d2edd?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 22, Name = "Pencil Case",                Brand = "Campus Core",        Category = "School",
            Description = "A zippered pencil case to keep supplies organized and ready for every class.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1588072432836-e10032774350?auto=format&fit=crop&w=800&q=80" },

        // ── Kitchen Stuff ────────────────────────────────────────────────────────
        new() { Id = 23, Name = "Reusable Water Bottle",      Brand = "Campus Core",        Category = "Kitchen Stuff",
            Description = "A 32 oz reusable water bottle to keep students hydrated throughout the school day.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1602143407151-7111542de6e8?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 24, Name = "Lunch Box Set",              Brand = "School Supply Drive",Category = "Kitchen Stuff",
            Description = "A durable lunch box with removable containers — great for home-packed school meals.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1585515320310-259814833e62?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 25, Name = "Plastic Storage Containers", Brand = "Home Basics",        Category = "Kitchen Stuff",
            Description = "A set of stackable plastic containers useful for snacks, leftovers, and meal prep.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1610557892470-55d9e80c0bce?auto=format&fit=crop&w=800&q=80" },

        // ── Cutlery — fixed image ────────────────────────────────────────────────
        new() { Id = 26, Name = "Cutlery Set",                Brand = "Home Basics",        Category = "Kitchen Stuff",
            Description = "A basic fork, knife, and spoon set — practical for dorm rooms and student housing.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1617791160505-6f00504e3519?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 27, Name = "Ceramic Mug",                Brand = "Home Basics",        Category = "Kitchen Stuff",
            Description = "A simple ceramic mug for morning coffee, tea, or instant noodles in a dorm room.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1572119865084-43c285814d63?auto=format&fit=crop&w=800&q=80" },

        // ── Appliances ───────────────────────────────────────────────────────────
        // Desk Lamp — fixed image
        new() { Id = 28, Name = "Desk Lamp",                  Brand = "Bright Start",       Category = "Appliances",
            Description = "An adjustable desk lamp perfect for late-night studying and homework sessions.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1507473885765-e6ed057f782c?auto=format&fit=crop&w=800&q=80" },

        // Electric Fan — better image
        new() { Id = 29, Name = "Electric Fan",               Brand = "Bright Start",       Category = "Appliances",
            Description = "A compact electric fan to keep dorm rooms and study spaces cool and comfortable.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1585771724684-38269d6639fd?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 30, Name = "Power Strip with USB",       Brand = "Bright Start",       Category = "Appliances",
            Description = "A 4-outlet power strip with USB ports — essential for students with multiple devices.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1558089687-f282ffcbc126?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 31, Name = "Alarm Clock",                Brand = "Bright Start",       Category = "Appliances",
            Description = "A simple battery-powered alarm clock to help students stay on schedule.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1563861826100-9cb868fdbe1c?auto=format&fit=crop&w=800&q=80" },

        new() { Id = 32, Name = "Mini Handheld Fan",          Brand = "Bright Start",       Category = "Appliances",
            Description = "A small USB-powered fan great for warm classrooms and study rooms.",
            Price = 0m, StockQuantity = 1,
            ImageUrl = "https://images.unsplash.com/photo-1625244695032-bcb6b4e74cf8?auto=format&fit=crop&w=800&q=80" },
    };
}