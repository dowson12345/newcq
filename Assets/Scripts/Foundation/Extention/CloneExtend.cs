using Newtonsoft.Json;

public static class CloneExtend
{
    public static T DeepClone<T>(this T obj)
    {
        string json = JsonConvert.SerializeObject(obj);
        return JsonConvert.DeserializeObject<T>(json);
    }
}