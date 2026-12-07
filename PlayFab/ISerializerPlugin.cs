using System;

namespace PlayFab
{
	// Token: 0x0200003D RID: 61
	public interface ISerializerPlugin : IPlayFabPlugin
	{
		// Token: 0x060003E1 RID: 993
		T DeserializeObject<T>(string serialized);

		// Token: 0x060003E2 RID: 994
		T DeserializeObject<T>(string serialized, object serializerStrategy);

		// Token: 0x060003E3 RID: 995
		object DeserializeObject(string serialized);

		// Token: 0x060003E4 RID: 996
		string SerializeObject(object obj);

		// Token: 0x060003E5 RID: 997
		string SerializeObject(object obj, object serializerStrategy);
	}
}
