using System;
using System.Collections.Generic;
using System.Net;
using PlayFab.SharedModels;

namespace PlayFab.Internal
{
	// Token: 0x020001C1 RID: 449
	public class CallRequestContainer
	{
		// Token: 0x040009CA RID: 2506
		public HttpRequestState HttpState = HttpRequestState.Idle;

		// Token: 0x040009CB RID: 2507
		public HttpWebRequest HttpRequest;

		// Token: 0x040009CC RID: 2508
		public string ApiEndpoint;

		// Token: 0x040009CD RID: 2509
		public string FullUrl;

		// Token: 0x040009CE RID: 2510
		public byte[] Payload;

		// Token: 0x040009CF RID: 2511
		public string JsonResponse;

		// Token: 0x040009D0 RID: 2512
		public PlayFabRequestCommon ApiRequest;

		// Token: 0x040009D1 RID: 2513
		public Dictionary<string, string> RequestHeaders;

		// Token: 0x040009D2 RID: 2514
		public PlayFabResultCommon ApiResult;

		// Token: 0x040009D3 RID: 2515
		public PlayFabError Error;

		// Token: 0x040009D4 RID: 2516
		public Action DeserializeResultJson;

		// Token: 0x040009D5 RID: 2517
		public Action InvokeSuccessCallback;

		// Token: 0x040009D6 RID: 2518
		public Action<PlayFabError> ErrorCallback;

		// Token: 0x040009D7 RID: 2519
		public object CustomData;

		// Token: 0x040009D8 RID: 2520
		public PlayFabApiSettings settings;

		// Token: 0x040009D9 RID: 2521
		public PlayFabAuthenticationContext context;

		// Token: 0x040009DA RID: 2522
		public IPlayFabInstanceApi instanceApi;
	}
}
