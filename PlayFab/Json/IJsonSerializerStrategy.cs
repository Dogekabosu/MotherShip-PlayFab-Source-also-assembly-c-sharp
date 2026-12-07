using System;
using System.CodeDom.Compiler;

namespace PlayFab.Json
{
	// Token: 0x02000057 RID: 87
	[GeneratedCode("simple-json", "1.0.0")]
	public interface IJsonSerializerStrategy
	{
		// Token: 0x0600048B RID: 1163
		bool TrySerializeNonPrimitiveObject(object input, out object output);

		// Token: 0x0600048C RID: 1164
		object DeserializeObject(object value, Type type);
	}
}
