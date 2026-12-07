using System;

namespace PlayFab
{
	// Token: 0x0200003E RID: 62
	public interface ITransportPlugin : IPlayFabPlugin
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060003E6 RID: 998
		bool IsInitialized { get; }

		// Token: 0x060003E7 RID: 999
		void Initialize();

		// Token: 0x060003E8 RID: 1000
		void Update();

		// Token: 0x060003E9 RID: 1001
		void OnDestroy();

		// Token: 0x060003EA RID: 1002
		void SimpleGetCall(string fullUrl, Action<byte[]> successCallback, Action<string> errorCallback);

		// Token: 0x060003EB RID: 1003
		void SimplePutCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback);

		// Token: 0x060003EC RID: 1004
		void SimplePostCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback);

		// Token: 0x060003ED RID: 1005
		void MakeApiCall(object reqContainer);

		// Token: 0x060003EE RID: 1006
		int GetPendingMessages();
	}
}
