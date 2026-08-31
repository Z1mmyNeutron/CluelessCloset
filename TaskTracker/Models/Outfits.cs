public class Outfit{
    public int Id{get; set;}
    public string Name{get; set;}
    public string Top{get; set;}
    public string Bottom{get; set;}
    public string Shoes{get; set;}
    public string Accessories{get; set;}
    public DateTime DateWorn{get; set;}
    public int BrandId{get; set;}
    public Brand Brand{get; set;}

}