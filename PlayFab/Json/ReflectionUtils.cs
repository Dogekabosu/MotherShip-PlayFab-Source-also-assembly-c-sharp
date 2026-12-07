using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace PlayFab.Json
{
	// Token: 0x02000059 RID: 89
	[GeneratedCode("reflection-utils", "1.0.0")]
	internal class ReflectionUtils
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x0001B3DB File Offset: 0x000195DB
		public static Type GetTypeInfo(Type type)
		{
			return type;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0001B3DE File Offset: 0x000195DE
		public static Attribute GetAttribute(MemberInfo info, Type type)
		{
			if (info == null || type == null || !Attribute.IsDefined(info, type))
			{
				return null;
			}
			return Attribute.GetCustomAttribute(info, type);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001B404 File Offset: 0x00019604
		public static Type GetGenericListElementType(Type type)
		{
			if (type == typeof(object))
			{
				return type;
			}
			foreach (Type type2 in ((IEnumerable<Type>)type.GetInterfaces()))
			{
				if (ReflectionUtils.IsTypeGeneric(type2) && type2.GetGenericTypeDefinition() == typeof(IList<>))
				{
					return ReflectionUtils.GetGenericTypeArguments(type2)[0];
				}
			}
			return ReflectionUtils.GetGenericTypeArguments(type)[0];
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001B494 File Offset: 0x00019694
		public static Attribute GetAttribute(Type objectType, Type attributeType)
		{
			if (objectType == null || attributeType == null || !Attribute.IsDefined(objectType, attributeType))
			{
				return null;
			}
			return Attribute.GetCustomAttribute(objectType, attributeType);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0001B4BA File Offset: 0x000196BA
		public static Type[] GetGenericTypeArguments(Type type)
		{
			return type.GetGenericArguments();
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0001B4C2 File Offset: 0x000196C2
		public static bool IsTypeGeneric(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsGenericType;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0001B4D0 File Offset: 0x000196D0
		public static bool IsTypeGenericeCollectionInterface(Type type)
		{
			if (!ReflectionUtils.IsTypeGeneric(type))
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(IList<>) || genericTypeDefinition == typeof(ICollection<>) || genericTypeDefinition == typeof(IEnumerable<>);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0001B524 File Offset: 0x00019724
		public static bool IsAssignableFrom(Type type1, Type type2)
		{
			return ReflectionUtils.GetTypeInfo(type1).IsAssignableFrom(ReflectionUtils.GetTypeInfo(type2));
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0001B538 File Offset: 0x00019738
		public static bool IsTypeDictionary(Type type)
		{
			if (typeof(IDictionary).IsAssignableFrom(type))
			{
				return true;
			}
			if (!ReflectionUtils.GetTypeInfo(type).IsGenericType)
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(IDictionary<, >) || genericTypeDefinition == typeof(Dictionary<, >);
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0001B593 File Offset: 0x00019793
		public static bool IsNullableType(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0001B5B9 File Offset: 0x000197B9
		public static object ToNullableType(object obj, Type nullableType)
		{
			if (obj != null)
			{
				return Convert.ChangeType(obj, Nullable.GetUnderlyingType(nullableType), CultureInfo.InvariantCulture);
			}
			return null;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0001B5D1 File Offset: 0x000197D1
		public static bool IsValueType(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsValueType;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0001B5DE File Offset: 0x000197DE
		public static IEnumerable<ConstructorInfo> GetConstructors(Type type)
		{
			return type.GetConstructors();
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0001B5E8 File Offset: 0x000197E8
		public static ConstructorInfo GetConstructorInfo(Type type, params Type[] argsType)
		{
			foreach (ConstructorInfo constructorInfo in ReflectionUtils.GetConstructors(type))
			{
				ParameterInfo[] parameters = constructorInfo.GetParameters();
				if (argsType.Length == parameters.Length)
				{
					int num = 0;
					bool flag = true;
					ParameterInfo[] parameters2 = constructorInfo.GetParameters();
					for (int i = 0; i < parameters2.Length; i++)
					{
						if (parameters2[i].ParameterType != argsType[num])
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						return constructorInfo;
					}
				}
			}
			return null;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0001B684 File Offset: 0x00019884
		public static IEnumerable<PropertyInfo> GetProperties(Type type)
		{
			return type.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001B68E File Offset: 0x0001988E
		public static IEnumerable<FieldInfo> GetFields(Type type)
		{
			return type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0001B698 File Offset: 0x00019898
		public static MethodInfo GetGetterMethodInfo(PropertyInfo propertyInfo)
		{
			return propertyInfo.GetGetMethod(true);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0001B6A1 File Offset: 0x000198A1
		public static MethodInfo GetSetterMethodInfo(PropertyInfo propertyInfo)
		{
			return propertyInfo.GetSetMethod(true);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0001B6AA File Offset: 0x000198AA
		public static ReflectionUtils.ConstructorDelegate GetContructor(ConstructorInfo constructorInfo)
		{
			return ReflectionUtils.GetConstructorByReflection(constructorInfo);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0001B6B2 File Offset: 0x000198B2
		public static ReflectionUtils.ConstructorDelegate GetContructor(Type type, params Type[] argsType)
		{
			return ReflectionUtils.GetConstructorByReflection(type, argsType);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001B6BB File Offset: 0x000198BB
		public static ReflectionUtils.ConstructorDelegate GetConstructorByReflection(ConstructorInfo constructorInfo)
		{
			return (object[] args) => constructorInfo.Invoke(args);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001B6D4 File Offset: 0x000198D4
		public static ReflectionUtils.ConstructorDelegate GetConstructorByReflection(Type type, params Type[] argsType)
		{
			ConstructorInfo constructorInfo = ReflectionUtils.GetConstructorInfo(type, argsType);
			if (!(constructorInfo == null))
			{
				return ReflectionUtils.GetConstructorByReflection(constructorInfo);
			}
			return null;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0001B6FA File Offset: 0x000198FA
		public static ReflectionUtils.GetDelegate GetGetMethod(PropertyInfo propertyInfo)
		{
			return ReflectionUtils.GetGetMethodByReflection(propertyInfo);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001B702 File Offset: 0x00019902
		public static ReflectionUtils.GetDelegate GetGetMethod(FieldInfo fieldInfo)
		{
			return ReflectionUtils.GetGetMethodByReflection(fieldInfo);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0001B70A File Offset: 0x0001990A
		public static ReflectionUtils.GetDelegate GetGetMethodByReflection(PropertyInfo propertyInfo)
		{
			MethodInfo methodInfo = ReflectionUtils.GetGetterMethodInfo(propertyInfo);
			return (object source) => methodInfo.Invoke(source, ReflectionUtils.EmptyObjects);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x0001B728 File Offset: 0x00019928
		public static ReflectionUtils.GetDelegate GetGetMethodByReflection(FieldInfo fieldInfo)
		{
			return (object source) => fieldInfo.GetValue(source);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0001B741 File Offset: 0x00019941
		public static ReflectionUtils.SetDelegate GetSetMethod(PropertyInfo propertyInfo)
		{
			return ReflectionUtils.GetSetMethodByReflection(propertyInfo);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0001B749 File Offset: 0x00019949
		public static ReflectionUtils.SetDelegate GetSetMethod(FieldInfo fieldInfo)
		{
			return ReflectionUtils.GetSetMethodByReflection(fieldInfo);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0001B751 File Offset: 0x00019951
		public static ReflectionUtils.SetDelegate GetSetMethodByReflection(PropertyInfo propertyInfo)
		{
			MethodInfo methodInfo = ReflectionUtils.GetSetterMethodInfo(propertyInfo);
			return delegate(object source, object value)
			{
				if (ReflectionUtils._1ObjArray == null)
				{
					ReflectionUtils._1ObjArray = new object[1];
				}
				ReflectionUtils._1ObjArray[0] = value;
				methodInfo.Invoke(source, ReflectionUtils._1ObjArray);
			};
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0001B76F File Offset: 0x0001996F
		public static ReflectionUtils.SetDelegate GetSetMethodByReflection(FieldInfo fieldInfo)
		{
			return delegate(object source, object value)
			{
				fieldInfo.SetValue(source, value);
			};
		}

		// Token: 0x0400043C RID: 1084
		private static readonly object[] EmptyObjects = new object[0];

		// Token: 0x0400043D RID: 1085
		[ThreadStatic]
		private static object[] _1ObjArray;

		// Token: 0x02000369 RID: 873
		// (Invoke) Token: 0x06000C99 RID: 3225
		public delegate object GetDelegate(object source);

		// Token: 0x0200036A RID: 874
		// (Invoke) Token: 0x06000C9D RID: 3229
		public delegate void SetDelegate(object source, object value);

		// Token: 0x0200036B RID: 875
		// (Invoke) Token: 0x06000CA1 RID: 3233
		public delegate object ConstructorDelegate(params object[] args);

		// Token: 0x0200036C RID: 876
		// (Invoke) Token: 0x06000CA5 RID: 3237
		public delegate TValue ThreadSafeDictionaryValueFactory<TKey, TValue>(TKey key);

		// Token: 0x0200036D RID: 877
		public sealed class ThreadSafeDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
		{
			// Token: 0x06000CA8 RID: 3240 RVA: 0x00040E74 File Offset: 0x0003F074
			public ThreadSafeDictionary(ReflectionUtils.ThreadSafeDictionaryValueFactory<TKey, TValue> valueFactory)
			{
				this._valueFactory = valueFactory;
			}

			// Token: 0x06000CA9 RID: 3241 RVA: 0x00040E90 File Offset: 0x0003F090
			private TValue Get(TKey key)
			{
				if (this._dictionary == null)
				{
					return this.AddValue(key);
				}
				TValue result;
				if (!this._dictionary.TryGetValue(key, out result))
				{
					return this.AddValue(key);
				}
				return result;
			}

			// Token: 0x06000CAA RID: 3242 RVA: 0x00040EC8 File Offset: 0x0003F0C8
			private TValue AddValue(TKey key)
			{
				TValue tvalue = this._valueFactory(key);
				object @lock = this._lock;
				lock (@lock)
				{
					if (this._dictionary == null)
					{
						this._dictionary = new Dictionary<TKey, TValue>();
						this._dictionary[key] = tvalue;
					}
					else
					{
						TValue result;
						if (this._dictionary.TryGetValue(key, out result))
						{
							return result;
						}
						Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>(this._dictionary);
						dictionary[key] = tvalue;
						this._dictionary = dictionary;
					}
				}
				return tvalue;
			}

			// Token: 0x06000CAB RID: 3243 RVA: 0x00040F68 File Offset: 0x0003F168
			public void Add(TKey key, TValue value)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000CAC RID: 3244 RVA: 0x00040F6F File Offset: 0x0003F16F
			public bool ContainsKey(TKey key)
			{
				return this._dictionary.ContainsKey(key);
			}

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x06000CAD RID: 3245 RVA: 0x00040F7D File Offset: 0x0003F17D
			public ICollection<TKey> Keys
			{
				get
				{
					return this._dictionary.Keys;
				}
			}

			// Token: 0x06000CAE RID: 3246 RVA: 0x00040F8A File Offset: 0x0003F18A
			public bool Remove(TKey key)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000CAF RID: 3247 RVA: 0x00040F91 File Offset: 0x0003F191
			public bool TryGetValue(TKey key, out TValue value)
			{
				value = this[key];
				return true;
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x00040FA1 File Offset: 0x0003F1A1
			public ICollection<TValue> Values
			{
				get
				{
					return this._dictionary.Values;
				}
			}

			// Token: 0x17000079 RID: 121
			public TValue this[TKey key]
			{
				get
				{
					return this.Get(key);
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x06000CB3 RID: 3251 RVA: 0x00040FBE File Offset: 0x0003F1BE
			public void Add(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000CB4 RID: 3252 RVA: 0x00040FC5 File Offset: 0x0003F1C5
			public void Clear()
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000CB5 RID: 3253 RVA: 0x00040FCC File Offset: 0x0003F1CC
			public bool Contains(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000CB6 RID: 3254 RVA: 0x00040FD3 File Offset: 0x0003F1D3
			public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
			{
				throw new NotImplementedException();
			}

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x00040FDA File Offset: 0x0003F1DA
			public int Count
			{
				get
				{
					return this._dictionary.Count;
				}
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x00040FE7 File Offset: 0x0003F1E7
			public bool IsReadOnly
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x06000CB9 RID: 3257 RVA: 0x00040FEE File Offset: 0x0003F1EE
			public bool Remove(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000CBA RID: 3258 RVA: 0x00040FF5 File Offset: 0x0003F1F5
			public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
			{
				return this._dictionary.GetEnumerator();
			}

			// Token: 0x06000CBB RID: 3259 RVA: 0x00041007 File Offset: 0x0003F207
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this._dictionary.GetEnumerator();
			}

			// Token: 0x040012EE RID: 4846
			private readonly object _lock = new object();

			// Token: 0x040012EF RID: 4847
			private readonly ReflectionUtils.ThreadSafeDictionaryValueFactory<TKey, TValue> _valueFactory;

			// Token: 0x040012F0 RID: 4848
			private Dictionary<TKey, TValue> _dictionary;
		}
	}
}
