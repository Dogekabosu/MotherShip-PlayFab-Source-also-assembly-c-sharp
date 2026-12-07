using System;
using System.Globalization;
using PlayFab.Internal;

namespace PlayFab.Json
{
	// Token: 0x02000051 RID: 81
	public class SimpleJsonInstance : ISerializerPlugin, IPlayFabPlugin
	{
		// Token: 0x06000450 RID: 1104 RVA: 0x00019692 File Offset: 0x00017892
		public T DeserializeObject<T>(string json)
		{
			return PlayFabSimpleJson.DeserializeObject<T>(json, SimpleJsonInstance.ApiSerializerStrategy);
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0001969F File Offset: 0x0001789F
		public T DeserializeObject<T>(string json, object jsonSerializerStrategy)
		{
			return PlayFabSimpleJson.DeserializeObject<T>(json, (IJsonSerializerStrategy)jsonSerializerStrategy);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x000196AD File Offset: 0x000178AD
		public object DeserializeObject(string json)
		{
			return PlayFabSimpleJson.DeserializeObject(json, typeof(object), SimpleJsonInstance.ApiSerializerStrategy);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x000196C4 File Offset: 0x000178C4
		public string SerializeObject(object json)
		{
			return PlayFabSimpleJson.SerializeObject(json, SimpleJsonInstance.ApiSerializerStrategy);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x000196D1 File Offset: 0x000178D1
		public string SerializeObject(object json, object jsonSerializerStrategy)
		{
			return PlayFabSimpleJson.SerializeObject(json, (IJsonSerializerStrategy)jsonSerializerStrategy);
		}

		// Token: 0x04000426 RID: 1062
		public static SimpleJsonInstance.PlayFabSimpleJsonCuztomization ApiSerializerStrategy = new SimpleJsonInstance.PlayFabSimpleJsonCuztomization();

		// Token: 0x02000367 RID: 871
		public class PlayFabSimpleJsonCuztomization : PocoJsonSerializerStrategy
		{
			// Token: 0x06000C95 RID: 3221 RVA: 0x00040CE4 File Offset: 0x0003EEE4
			public override object DeserializeObject(object value, Type type)
			{
				string text = value as string;
				if (text == null)
				{
					return base.DeserializeObject(value, type);
				}
				Type underlyingType = Nullable.GetUnderlyingType(type);
				if (underlyingType != null)
				{
					return this.DeserializeObject(value, underlyingType);
				}
				if (type.GetTypeInfo().IsEnum)
				{
					return Enum.Parse(type, (string)value, true);
				}
				double value2;
				if (type == typeof(DateTime))
				{
					DateTime dateTime;
					if (DateTime.TryParseExact(text, PlayFabUtil._defaultDateTimeFormats, CultureInfo.InvariantCulture, PlayFabUtil.DateTimeStyles, out dateTime))
					{
						return dateTime;
					}
				}
				else if (type == typeof(DateTimeOffset))
				{
					DateTimeOffset dateTimeOffset;
					if (DateTimeOffset.TryParseExact(text, PlayFabUtil._defaultDateTimeFormats, CultureInfo.InvariantCulture, PlayFabUtil.DateTimeStyles, out dateTimeOffset))
					{
						return dateTimeOffset;
					}
				}
				else if (type == typeof(TimeSpan) && double.TryParse(text, out value2))
				{
					return TimeSpan.FromSeconds(value2);
				}
				return base.DeserializeObject(value, type);
			}

			// Token: 0x06000C96 RID: 3222 RVA: 0x00040DD0 File Offset: 0x0003EFD0
			protected override bool TrySerializeKnownTypes(object input, out object output)
			{
				if (input.GetType().GetTypeInfo().IsEnum)
				{
					output = input.ToString();
					return true;
				}
				if (input is DateTime)
				{
					output = ((DateTime)input).ToString(PlayFabUtil._defaultDateTimeFormats[2], CultureInfo.InvariantCulture);
					return true;
				}
				if (input is DateTimeOffset)
				{
					output = ((DateTimeOffset)input).ToString(PlayFabUtil._defaultDateTimeFormats[2], CultureInfo.InvariantCulture);
					return true;
				}
				if (input is TimeSpan)
				{
					output = ((TimeSpan)input).TotalSeconds;
					return true;
				}
				return base.TrySerializeKnownTypes(input, out output);
			}
		}
	}
}
