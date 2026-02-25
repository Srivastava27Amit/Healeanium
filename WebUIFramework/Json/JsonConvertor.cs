using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using System;
using System.Collections.Generic;
using System.IO;

namespace WebUIFramework.Json
{
    public class JsonConvertor
    {
        /// <summary>
        /// Serializes the specified object to a JSON string.
        /// </summary>
        /// <param name="body"></param>
        /// <returns></returns>
        public static string SerializeJson(Object body)
        {
            string bodyString = JsonConvert.SerializeObject(body);
            // When serializing a string, it appends " at the beginning end end of the string
            if (body is String)
            {
                bodyString = bodyString.Remove(bodyString.Length - 1);
                bodyString = bodyString.Remove(0, 1);
            }
            return bodyString;
        }

        /// <summary>
        /// Deserialize Response.
        /// </summary>
        /// <typeparam name="T">The type of returned object.</typeparam>
        /// <param name="data">Object to deserialize.</param>
        /// <returns>Deserialized object.</returns>
        public static T Deserialize<T>(string data)
        {
            return JsonConvert.DeserializeObject<T>(data);
        }

        /// <summary>
        /// Verifies if JSON matches the JSON schema.
        /// </summary>
        /// <param name="jsonSchema">JSON schema to match with.</param>
        /// <param name="json">JSON to match.</param>
        /// <returns>true if JSON matches otherwise false with list of errors.</returns>
        public static (bool, IList<string>) IsJsonObjectValid(string jsonSchema, string json)
        {
            var schema = JSchema.Parse(jsonSchema);
            var jsonData = JToken.Parse(json);

            return (jsonData.IsValid(schema, out IList<string> errorMessages), errorMessages);
        }

        /// <summary>
        /// Read and Deserialize JSON from a stream
        /// </summary>
        /// <param name="stream"></param>
        /// <returns>Deserialized JSON data</returns>
        public static T DeserializeJSONFromStream<T>(Stream stream)
        {
            var serializer = new JsonSerializer();

            using (var sr = new StreamReader(stream))
            using (var jsonTextReader = new JsonTextReader(sr))
            {
                return serializer.Deserialize<T>(jsonTextReader);
            }
        }

        /// <summary>
        /// Parse the json
        /// </summary>
        /// <param name="jsonString"></param>
        /// <returns></returns>
        public static JObject JSonParse(string jsonString)
        {
            JObject json = JObject.Parse(jsonString);
            return json;
        }

        /// <summary>
        /// Remove property from Json
        /// </summary>
        /// <param name="jsonString"></param>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public static JObject RemovePropertyFromJson(JObject jsonString, string propertyName)
        {
            JObject jo = JObject.Parse(JsonConvert.SerializeObject(jsonString));
            jo.Property(propertyName).Remove();
            return jo;
        }
    }
}