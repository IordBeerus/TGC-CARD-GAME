using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;
using UnityEngine;

namespace GA
{
	public static class JsonSerialization
	{
		private class FloatConverter : JsonConverter<float>
		{
			public override void WriteJson(JsonWriter writer, float value, JsonSerializer serializer)
			{
				float value2 = (float)Math.Round(value, 3);
				writer.WriteValue(value2);
			}

			public override float ReadJson(JsonReader reader, Type objectType, float existingValue, bool hasExistingValue, JsonSerializer serializer)
			{
				return Convert.ToSingle(reader.Value, CultureInfo.InvariantCulture);
			}
		}

		private class Vector3Converter : JsonConverter<Vector3>
		{
			public override void WriteJson(JsonWriter writer, Vector3 value, JsonSerializer serializer)
			{
				writer.WriteStartObject();
				writer.WritePropertyName("x");
				writer.WriteValue(value.x);
				writer.WritePropertyName("y");
				writer.WriteValue(value.y);
				writer.WritePropertyName("z");
				writer.WriteValue(value.z);
				writer.WriteEndObject();
			}

			public override Vector3 ReadJson(JsonReader reader, Type objectType, Vector3 existingValue, bool hasExistingValue, JsonSerializer serializer)
			{
				float x = 0f;
				float y = 0f;
				float z = 0f;
				if (reader.TokenType == JsonToken.Null)
				{
					return default;
				}
				while (reader.Read())
				{
					if (reader.TokenType == JsonToken.PropertyName)
					{
						string text = (string)reader.Value;
						reader.Read();
						switch (text)
						{
						case "x":
							x = Convert.ToSingle(reader.Value, CultureInfo.InvariantCulture);
							break;
						case "y":
							y = Convert.ToSingle(reader.Value, CultureInfo.InvariantCulture);
							break;
						case "z":
							z = Convert.ToSingle(reader.Value, CultureInfo.InvariantCulture);
							break;
						}
					}
					else if (reader.TokenType == JsonToken.EndObject)
					{
						break;
					}
				}
				return new Vector3(x, y, z);
			}
		}

		private class QuaternionConverter : JsonConverter<Quaternion>
		{
			public override void WriteJson(JsonWriter writer, Quaternion value, JsonSerializer serializer)
			{
				writer.WriteStartObject();
				writer.WritePropertyName("x");
				writer.WriteValue(value.x);
				writer.WritePropertyName("y");
				writer.WriteValue(value.y);
				writer.WritePropertyName("z");
				writer.WriteValue(value.z);
				writer.WritePropertyName("w");
				writer.WriteValue(value.w);
				writer.WriteEndObject();
			}

			public override Quaternion ReadJson(JsonReader reader, Type objectType, Quaternion existingValue, bool hasExistingValue, JsonSerializer serializer)
			{
				float x = 0f;
				float y = 0f;
				float z = 0f;
				float w = 0f;
				if (reader.TokenType == JsonToken.Null)
				{
					return default;
				}
				while (reader.Read())
				{
					if (reader.TokenType == JsonToken.PropertyName)
					{
						string text = (string)reader.Value;
						reader.Read();
						switch (text)
						{
						case "x":
							x = Convert.ToSingle(reader.Value, CultureInfo.InvariantCulture);
							break;
						case "y":
							y = Convert.ToSingle(reader.Value, CultureInfo.InvariantCulture);
							break;
						case "z":
							z = Convert.ToSingle(reader.Value, CultureInfo.InvariantCulture);
							break;
						case "w":
							w = Convert.ToSingle(reader.Value, CultureInfo.InvariantCulture);
							break;
						}
					}
					else if (reader.TokenType == JsonToken.EndObject)
					{
						break;
					}
				}
				return new Quaternion(x, y, z, w);
			}
		}

		private class BoolToIntConverter : JsonConverter<bool>
		{
			public override void WriteJson(JsonWriter writer, bool value, JsonSerializer serializer)
			{
				writer.WriteValue(value ? 1 : 0);
			}

			public override bool ReadJson(JsonReader reader, Type objectType, bool existingValue, bool hasExistingValue, JsonSerializer serializer)
			{
				if (reader.Value == null)
				{
					return false;
				}
				if (reader.Value is long num)
				{
					return num != 0;
				}
				if (reader.Value is int num2)
				{
					return num2 != 0;
				}
				object value = reader.Value;
				if (value is bool)
				{
					return (bool)value;
				}
				return false;
			}
		}

		private static JsonSerializerSettings s_Settings;

		private static JsonSerializer s_Serializer;

		public static JsonSerializerSettings Settings => s_Settings;

		public static JsonSerializer Serializer => s_Serializer;

		public static void Init()
		{
			s_Settings = new JsonSerializerSettings
			{
				Formatting = Formatting.None,
				NullValueHandling = NullValueHandling.Ignore,
				FloatFormatHandling = FloatFormatHandling.DefaultValue,
				Culture = CultureInfo.InvariantCulture,
				DefaultValueHandling = DefaultValueHandling.Ignore,
				MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
				ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
				Converters = new List<JsonConverter>
				{
					new Vector3Converter(),
					new QuaternionConverter()
				}
			};
			s_Serializer = JsonSerializer.Create(s_Settings);
		}
	}
}
