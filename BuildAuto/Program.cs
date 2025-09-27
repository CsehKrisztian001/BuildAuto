using Newtonsoft.Json;

namespace BuildAuto
{
    internal class Program
    {
        private static void First(string json)
        {
            JsonClass? jsonClass = JsonConvert.DeserializeObject<JsonClass>(json);

            if (jsonClass != null)
            {
                Console.WriteLine(jsonClass.ToString());
            }
        }

        private class JsonClass
        {
            public string Message1 { get; set; } = string.Empty;
            public string Message2 { get; set; } = string.Empty;

            public override string ToString()
            {
                return $"{Message1}, {Message2}";
            }
        }

        static void Main(string[] args)
        {
            JsonClass jsonClass = new JsonClass();
            jsonClass.Message1 = "Hello";
            jsonClass.Message2 = "World";

            string json = JsonConvert.SerializeObject(jsonClass);

            First(json);
        }
    }
}
