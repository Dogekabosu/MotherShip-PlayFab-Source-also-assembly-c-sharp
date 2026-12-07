using System;
using System.Collections.Generic;

namespace PlayFab
{
	// Token: 0x02000048 RID: 72
	public class PluginContractKeyComparator : EqualityComparer<PluginContractKey>
	{
		// Token: 0x0600043E RID: 1086 RVA: 0x000194D0 File Offset: 0x000176D0
		public override bool Equals(PluginContractKey x, PluginContractKey y)
		{
			return x._pluginContract == y._pluginContract && x._pluginName.Equals(y._pluginName);
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x000194F3 File Offset: 0x000176F3
		public override int GetHashCode(PluginContractKey obj)
		{
			return (int)(obj._pluginContract + obj._pluginName.GetHashCode());
		}
	}
}
