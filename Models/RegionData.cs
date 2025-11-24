namespace RegionInfoMap.Models
{
    public class RegionData
    {
        public string Name { get; set;}
        public Dictionary<string,CategoryData> Categories { get; set;}
    }
}
