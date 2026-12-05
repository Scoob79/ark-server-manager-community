using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServerManagerTool.Common.Interfaces;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Common.JsonConverters;

public class NullableValueConverter<T> : JsonConverter
{
	public override bool CanRead => true;

	public override bool CanWrite => true;

	public override bool CanConvert(Type objectType)
	{
		if (objectType == typeof(NullableValue<int>))
		{
			return true;
		}
		if (objectType == typeof(NullableValue<float>))
		{
			return true;
		}
		return false;
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
		{
			INullableValue obj = Activator.CreateInstance(objectType) as INullableValue;
			if (obj != null)
			{
				obj.SetValue(existingValue);
				return obj;
			}
			return obj;
		}
		if (reader.TokenType == JsonToken.StartObject)
		{
			JObject jObject = JObject.Load(reader);
			object obj2 = Activator.CreateInstance(objectType);
			serializer.Populate(jObject.CreateReader(), obj2);
			return obj2;
		}
		if (reader.TokenType == JsonToken.Integer)
		{
			JValue jValue = JToken.Load(reader) as JValue;
			NullableValue<int> nullableValue = Activator.CreateInstance(objectType) as NullableValue<int>;
			nullableValue?.SetValue(existingValue);
			if (nullableValue != null && jValue != null && jValue.Value != null && int.TryParse(jValue.Value.ToString(), out var result))
			{
				nullableValue.SetValue(result);
				return nullableValue;
			}
		}
		if (reader.TokenType == JsonToken.Float)
		{
			JValue jValue2 = JToken.Load(reader) as JValue;
			NullableValue<int> nullableValue2 = Activator.CreateInstance(objectType) as NullableValue<int>;
			nullableValue2?.SetValue(existingValue);
			if (nullableValue2 != null && jValue2 != null && jValue2.Value != null && float.TryParse(jValue2.Value.ToString(), out var result2))
			{
				nullableValue2.SetValue(result2);
				return nullableValue2;
			}
		}
		return Activator.CreateInstance(objectType);
	}

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		if (value != null && value is NullableValue<int> && ((NullableValue<int>)value).HasValue)
		{
			serializer.Serialize(writer, ((NullableValue<int>)value).Value);
		}
		else if (value != null && value is NullableValue<float> && ((NullableValue<float>)value).HasValue)
		{
			serializer.Serialize(writer, ((NullableValue<float>)value).Value);
		}
		else
		{
			serializer.Serialize(writer, null);
		}
	}
}
