namespace BlazorApp1.Components.Pages
{
public class Island
{
    public String Name ; 
    public String Image  ;
    public String Description  ;
    public String Region;
    public String Slug;
    public String Capital;
    public String[] Attractions { get; set; } = [];
    
    public Island(String name, String description, String region, String capital = "" ) {
        this.Name = name;
        this.Description = description;
        this.Region = region;
        this.Capital = capital;
        this.Attractions = Attractions;
        Image = $"/images/{Name.ToLower().Replace(" ", "_")}.jpg";
        Slug = Name.ToLower().Replace(" ", "_");
    }


}


}