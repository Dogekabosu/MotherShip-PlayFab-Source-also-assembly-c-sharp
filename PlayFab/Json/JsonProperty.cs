using System;

namespace PlayFab.Json
{
	// Token: 0x02000053 RID: 83
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public class JsonProperty : Attribute
	{
		// Token: 0x0400042A RID: 1066
		public string PropertyName;

		// Token: 0x0400042B RID: 1067
		public NullValueHandling NullValueHandling;
	}
}
