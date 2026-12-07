using System;
using PlayFab.SharedModels;

namespace PlayFab.Internal
{
	// Token: 0x020001C4 RID: 452
	public class ApiProcessingEventArgs
	{
		// Token: 0x06000656 RID: 1622 RVA: 0x0001D654 File Offset: 0x0001B854
		public TRequest GetRequest<TRequest>() where TRequest : PlayFabRequestCommon
		{
			return this.Request as TRequest;
		}

		// Token: 0x040009E7 RID: 2535
		public string ApiEndpoint;

		// Token: 0x040009E8 RID: 2536
		public ApiProcessingEventType EventType;

		// Token: 0x040009E9 RID: 2537
		public PlayFabRequestCommon Request;

		// Token: 0x040009EA RID: 2538
		public PlayFabResultCommon Result;
	}
}
