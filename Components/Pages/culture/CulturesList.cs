

namespace BlazorApp1.Components.Pages.culture;

public class Culture
{
    public Culture(string name, string type, string description)
    {
        Name = name;
        Type = type;
        Description = description;
    }

    public string Name { get; init; }
    public string Type { get; init; }
    public string Description { get; init; }
    public String Image { get;
        init => Image = $"/image/{Name.ToLowerInvariant()}";
    }
}

public static class CultureList
{
    public static List<Culture> FeaturedCultureItems = [
        new(
            name: "Fox Hill Day Festival", 
            type: "Event", 
            description: "The oldest celebration in the Bahamas, held around the second weekday in august."
            ),
        new(
            name: "Junkanoo", 
            type: "Event", 
            description: "Junkanoo is the mest popular folk art express in The Bahamas."
            ),
        new(
            name: "Andros Crab Fest", 
            type: "Event", 
            description: "An annual festival held in june at Fresh Creek."
            ),
        // Different Stuff
        new(
            name: "Conch", 
            type: "Food", 
            description: "Local Delicacy"
            ),
        new(
            name: "Conch", 
            type: "Food", 
            description: "Local Delicacy"
            ),
        new(
            name: "Conch", 
            type: "Food", 
            description: "Local Delicacy"
            ),
        // Different Stuff
        new(
            name: "Conch", 
            type: "Music", 
            description: "Local Delicacy"
            ),
        new(
            name: "Conch", 
            type: "Music", 
            description: "Local Delicacy"
            ),
        new(
            name: "Conch", 
            type: "Music", 
            description: "Local Delicacy"
            ),
        // Different Stuff
        new(
            name: "Conch", 
            type: "Food", 
            description: "Local Delicacy"
            ),
        new(
            name: "Conch", 
            type: "Food", 
            description: "Local Delicacy"
            ),
        new(
            name: "Conch", 
            type: "Food", 
            description: "Local Delicacy"
            ),
        // Different Stuff
        new(
            name: "Conch", 
            type: "Food", 
            description: "Local Delicacy"
            ),
        new(
            name: "Conch Fritters", 
            type: "Food", 
            description: "Local Delicacy"
            ),
        new(
            name: "Conch", 
            type: "Food", 
            description: "Local Delicacy"
            ),
        ];
}