using System;
using Newtonsoft.Json;
using UnityEngine;

namespace CP_SDK.Config.JsonConverters
{
    public class ColorConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            if (objectType == typeof(Color)) return true;
            return false;
        }

        public override object ReadJson(
            JsonReader     reader,
            Type           objectType,
            object         existingValue,
            JsonSerializer serializer)
        {
            object t  = serializer.Deserialize(reader);
            var    iv = JsonConvert.DeserializeObject<Color>(t.ToString());
            return iv;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var v = (Color)value;

            writer.WriteStartObject();
            writer.WritePropertyName("r");
            writer.WriteValue(v.r);
            writer.WritePropertyName("g");
            writer.WriteValue(v.g);
            writer.WritePropertyName("b");
            writer.WriteValue(v.b);
            writer.WritePropertyName("a");
            writer.WriteValue(v.a);
            writer.WriteEndObject();
        }
    }
}
