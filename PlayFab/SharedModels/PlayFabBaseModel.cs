using System;

namespace PlayFab.SharedModels
{
	// Token: 0x0200004B RID: 75
	public class PlayFabBaseModel
	{
		// Token: 0x0600044A RID: 1098 RVA: 0x00019657 File Offset: 0x00017857
		public string ToJson()
		{
			return PluginManager.GetPlugin<ISerializerPlugin>(PluginContract.PlayFab_Serializer, "").SerializeObject(this);
		}
	}
}
