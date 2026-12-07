using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001AE RID: 430
	[Serializable]
	public class PostFunctionResultForPlayerTriggeredActionRequest : PlayFabRequestCommon
	{
		// Token: 0x0400098A RID: 2442
		public EntityKey Entity;

		// Token: 0x0400098B RID: 2443
		public ExecuteFunctionResult FunctionResult;

		// Token: 0x0400098C RID: 2444
		public PlayerProfileModel PlayerProfile;

		// Token: 0x0400098D RID: 2445
		public PlayStreamEventEnvelopeModel PlayStreamEventEnvelope;
	}
}
