

namespace BlazorApp1.Components.Pages.culture;

public class Culture
{
    public Culture(string name, string type, string description)
    {
        Name = name;
        Type = type;
        Description = description;
        var slug = name.ToLowerInvariant()
            .Replace("'", "")
            .Replace("&", "and")
            .Replace(" ", "_");
        Image = $"/images/culture/{slug}.jpg";
    }

    public string Name { get; init; }
    public string Type { get; init; }
    public string Description { get; init; }
    public string Image { get; init; }
}

public static class CultureList
{
    public static List<Culture> FeaturedCultureItems = [
        // Events
        new(
            name: "Fox Hill Day Festival",
            type: "Events",
            description: "The oldest celebration in The Bahamas, linked to Emancipation and held on the second Monday in August."
            ),
        new(
            name: "Junkanoo",
            type: "Events",
            description: "The most popular folk art expression in The Bahamas, celebrated with early-morning street parades of colorful costumes and live music on Boxing Day and New Year's Morning."
            ),
        new(
            name: "Andros Crab Fest",
            type: "Events",
            description: "An annual festival held in June at Fresh Creek, Andros, celebrating the island's heritage and crab industry."
            ),
        new(
            name: "Eleuthera Pineapple Festival",
            type: "Events",
            description: "Held in Gregory Town, Eleuthera during the first week of June, honoring the island's agricultural heritage with culinary competitions, interactive games, and live music."
            ),
        new(
            name: "National Family Island Regatta",
            type: "Events",
            description: "An iconic annual sailing celebration held every April in George Town, Exuma, featuring traditional Bahamian sloops competing across multiple classes."
            ),
        new(
            name: "Cat Island Rake 'n' Scrape Festival",
            type: "Events",
            description: "An annual June festival on Cat Island celebrating local music with live performances by island and national artists, down-home cuisine, and authentic crafts."
            ),
        // Food
        new(
            name: "Conch Salad",
            type: "Food",
            description: "Fresh diced raw conch tossed with onions, sweet peppers, lime, and orange juice (often spiced up with goat peppers), and a local favorite at spots like Potter's Cay."
            ),
        new(
            name: "Conch Fritters",
            type: "Food",
            description: "Ground conch mixed with sweet pepper, onion, and celery in a seasoned batter, deep-fried until golden and served with cocktail sauce."
            ),
        new(
            name: "Boil Fish",
            type: "Food",
            description: "Local grouper or fresh fish simmered with potatoes, onions, butter, hot sauce, and fresh citrus juice (lemon, lime, or sour orange)."
            ),
        new(
            name: "Chicken Souse",
            type: "Food",
            description: "A tangy lime-juice broth simmered with chicken, potatoes, onions, carrots, celery, allspice, and Bahamian red peppers."
            ),
        new(
            name: "Johnny Cake",
            type: "Food",
            description: "A lightly sweet, dense pan bread baked with flour, cornmeal, sugar, milk, egg, and butter, traditionally served hot with butter."
            ),
        new(
            name: "Guava Duff",
            type: "Food",
            description: "A nostalgic native dessert of soft, steamed dough rolled with chopped guavas and topped with a warm, sweet guava or creamy rum-butter sauce."
            ),
        // Music
        new(
            name: "Rake and Scrape",
            type: "Music",
            description: "A lively traditional genre brought to Cat Island by Turks and Caicos immigrants between the 1920s and 1940s, defined by the rhythmic scraping of a hand saw paired with a fire-tuned goatskin drum."
            ),
        new(
            name: "Goombay",
            type: "Music",
            description: "A distinctive Bahamian song-and-dance style named after a West African drum (goom-ba), popularized by pioneering artists like \"Blind\" Blake Higgs and George Symonette."
            ),
        new(
            name: "Bahamian Calypso",
            type: "Music",
            description: "A celebrated island style pioneered locally by pianist George Symonette the \"Father of Calypso\" and carried into the 1970s by legendary recording artists like Ronnie Butler, Eddie Minnis, and King Eric."
            ),
        new(
            name: "Quadrille & Ringplay Music",
            type: "Music",
            description: "Traditional folk music performed to accompany classic Bahamian set dances and community traditions, including the Bahamian Quadrille, Heel & Toe Polka, and Ring Play."
            ),
        ];
}