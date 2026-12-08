namespace Store.Infrastructure.Persistence.Seeding;

/// <summary>Demo catalog used to make a fresh installation look like a real store.</summary>
internal static class SampleCatalog
{
    public sealed record SampleProduct(string Name, string Description, decimal Price, int Stock);

    public sealed record SampleCategory(string Name, string Description, SampleProduct[] Products);

    public static readonly SampleCategory[] Categories =
    [
        new("Electronics", "Gadgets and devices for work and play.",
        [
            new("Wireless Noise-Cancelling Headphones", "Over-ear headphones with active noise cancelling, 30-hour battery life and fast USB-C charging.", 199.99m, 25),
            new("Smart Watch Series 5", "Fitness tracking, heart-rate monitoring, GPS and a bright always-on display in a water-resistant case.", 249.00m, 18),
            new("Portable Bluetooth Speaker", "Compact waterproof speaker with deep bass and 12 hours of playtime.", 59.99m, 40),
            new("4K Action Camera", "Shoot stabilised 4K video at 60 fps. Waterproof to 10 metres without a case.", 179.50m, 4),
            new("Mechanical Keyboard", "Tenkeyless keyboard with hot-swappable switches and per-key RGB lighting.", 89.90m, 32),
        ]),
        new("Fashion", "Clothing and accessories for every season.",
        [
            new("Classic Denim Jacket", "A timeless mid-wash denim jacket with a relaxed fit and button-flap pockets.", 69.00m, 22),
            new("Leather Crossbody Bag", "Full-grain leather bag with an adjustable strap and three inner compartments.", 120.00m, 12),
            new("Everyday Cotton T-Shirt", "Soft, breathable organic cotton tee with a regular fit.", 19.99m, 120),
            new("Aviator Sunglasses", "Polarised lenses with UV400 protection in a lightweight metal frame.", 45.00m, 3),
        ]),
        new("Home & Kitchen", "Everything to make your home more comfortable.",
        [
            new("Pour-Over Coffee Set", "Glass carafe, stainless steel filter and a gooseneck kettle for the perfect brew.", 54.95m, 30),
            new("Cast Iron Skillet", "Pre-seasoned 26 cm skillet that goes from stovetop to oven.", 39.00m, 45),
            new("Linen Bedding Set", "Stone-washed linen duvet cover and two pillowcases. Gets softer with every wash.", 149.00m, 9),
            new("Aromatherapy Diffuser", "Ultrasonic diffuser with ambient light and auto shut-off.", 29.99m, 2),
        ]),
        new("Books", "Stories and ideas worth your time.",
        [
            new("The Pragmatic Programmer", "Timeless advice on becoming a better software developer.", 42.00m, 28),
            new("Clean Architecture", "A craftsman's guide to software structure and design.", 37.50m, 19),
            new("Atomic Habits", "An easy and proven way to build good habits and break bad ones.", 18.99m, 60),
            new("Dune", "Frank Herbert's science-fiction epic of politics, religion and survival on a desert planet.", 12.99m, 0),
        ]),
        new("Sports & Outdoors", "Gear for an active lifestyle.",
        [
            new("Yoga Mat Pro", "Extra-thick non-slip mat with an alignment guide and carry strap.", 34.00m, 50),
            new("Insulated Water Bottle", "Keeps drinks cold for 24 hours or hot for 12. 750 ml, leak-proof lid.", 24.95m, 80),
            new("Trail Running Shoes", "Grippy outsole and cushioned midsole for long runs on rough ground.", 129.00m, 15),
            new("Adjustable Dumbbells", "Pair of dumbbells adjustable from 2 to 24 kg with a quick-change dial.", 299.00m, 5),
        ]),
        new("Beauty & Care", "Skincare and self-care essentials.",
        [
            new("Hydrating Face Serum", "Hyaluronic acid serum that plumps and hydrates all skin types.", 27.50m, 35),
            new("Natural Bamboo Toothbrush Set", "Pack of four biodegradable toothbrushes with charcoal bristles.", 9.99m, 100),
            new("Vitamin C Brightening Cream", "Daily moisturiser that evens skin tone and boosts radiance.", 32.00m, 1),
        ]),
    ];
}
