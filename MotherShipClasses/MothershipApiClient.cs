using System;
using System.Runtime.InteropServices;

// Token: 0x02000188 RID: 392
public class MothershipApiClient : IDisposable
{
	// Token: 0x06001309 RID: 4873 RVA: 0x0003A275 File Offset: 0x00038475
	internal MothershipApiClient(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600130A RID: 4874 RVA: 0x0003A291 File Offset: 0x00038491
	internal static HandleRef getCPtr(MothershipApiClient obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600130B RID: 4875 RVA: 0x0003A2A8 File Offset: 0x000384A8
	internal static HandleRef swigRelease(MothershipApiClient obj)
	{
		if (obj == null)
		{
			return new HandleRef(null, IntPtr.Zero);
		}
		if (!obj.swigCMemOwn)
		{
			throw new ApplicationException("Cannot release ownership as memory is not owned");
		}
		HandleRef result = obj.swigCPtr;
		obj.swigCMemOwn = false;
		obj.Dispose();
		return result;
	}

	// Token: 0x0600130C RID: 4876 RVA: 0x0003A2E0 File Offset: 0x000384E0
	~MothershipApiClient()
	{
		this.Dispose(false);
	}

	// Token: 0x0600130D RID: 4877 RVA: 0x0003A310 File Offset: 0x00038510
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600130E RID: 4878 RVA: 0x0003A320 File Offset: 0x00038520
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipApiClient(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600130F RID: 4879 RVA: 0x0003A398 File Offset: 0x00038598
	public virtual void SetHttpRequestDelegate(MothershipSendHTTPRequestDelegateWrapper inSendRequestDelegate)
	{
		MothershipApiPINVOKE.MothershipApiClient_SetHttpRequestDelegate(this.swigCPtr, MothershipSendHTTPRequestDelegateWrapper.getCPtr(inSendRequestDelegate));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001310 RID: 4880 RVA: 0x0003A3B8 File Offset: 0x000385B8
	public virtual void SetWebSocketDelegate(MothershipWebSocketDelegateWrapper inWebsocketDelegate)
	{
		MothershipApiPINVOKE.MothershipApiClient_SetWebSocketDelegate(this.swigCPtr, MothershipWebSocketDelegateWrapper.getCPtr(inWebsocketDelegate));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001311 RID: 4881 RVA: 0x0003A3D8 File Offset: 0x000385D8
	public virtual void ReceiveHttpResponse(MothershipHTTPResponse response)
	{
		MothershipApiPINVOKE.MothershipApiClient_ReceiveHttpResponse(this.swigCPtr, MothershipHTTPResponse.getCPtr(response));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001312 RID: 4882 RVA: 0x0003A3F8 File Offset: 0x000385F8
	public virtual void ReceiveWebsocketMessage(MothershipWebSocketResponse response)
	{
		MothershipApiPINVOKE.MothershipApiClient_ReceiveWebsocketMessage(this.swigCPtr, MothershipWebSocketResponse.getCPtr(response));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001313 RID: 4883 RVA: 0x0003A418 File Offset: 0x00038618
	public virtual void Tick(float deltaTimeInSeconds)
	{
		MothershipApiPINVOKE.MothershipApiClient_Tick(this.swigCPtr, deltaTimeInSeconds);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001314 RID: 4884 RVA: 0x0003A433 File Offset: 0x00038633
	public virtual void SetLogDelegate(MothershipLogDelegateWrapper logDelegate)
	{
		MothershipApiPINVOKE.MothershipApiClient_SetLogDelegate(this.swigCPtr, MothershipLogDelegateWrapper.getCPtr(logDelegate));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001315 RID: 4885 RVA: 0x0003A453 File Offset: 0x00038653
	public virtual void Log(MothershipLogLevel level, string message)
	{
		MothershipApiPINVOKE.MothershipApiClient_Log(this.swigCPtr, (int)level, message);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400038C RID: 908
	private HandleRef swigCPtr;

	// Token: 0x0400038D RID: 909
	protected bool swigCMemOwn;

	// Token: 0x02000388 RID: 904
	public class MothershipInflightRequest : IDisposable
	{
		// Token: 0x0600473B RID: 18235 RVA: 0x00076E9A File Offset: 0x0007509A
		internal MothershipInflightRequest(IntPtr cPtr, bool cMemoryOwn)
		{
			this.swigCMemOwn = cMemoryOwn;
			this.swigCPtr = new HandleRef(this, cPtr);
		}

		// Token: 0x0600473C RID: 18236 RVA: 0x00076EB6 File Offset: 0x000750B6
		internal static HandleRef getCPtr(MothershipApiClient.MothershipInflightRequest obj)
		{
			if (obj != null)
			{
				return obj.swigCPtr;
			}
			return new HandleRef(null, IntPtr.Zero);
		}

		// Token: 0x0600473D RID: 18237 RVA: 0x00076ECD File Offset: 0x000750CD
		internal static HandleRef swigRelease(MothershipApiClient.MothershipInflightRequest obj)
		{
			if (obj == null)
			{
				return new HandleRef(null, IntPtr.Zero);
			}
			if (!obj.swigCMemOwn)
			{
				throw new ApplicationException("Cannot release ownership as memory is not owned");
			}
			HandleRef result = obj.swigCPtr;
			obj.swigCMemOwn = false;
			obj.Dispose();
			return result;
		}

		// Token: 0x0600473E RID: 18238 RVA: 0x00076F04 File Offset: 0x00075104
		~MothershipInflightRequest()
		{
			this.Dispose(false);
		}

		// Token: 0x0600473F RID: 18239 RVA: 0x00076F34 File Offset: 0x00075134
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06004740 RID: 18240 RVA: 0x00076F44 File Offset: 0x00075144
		protected virtual void Dispose(bool disposing)
		{
			lock (this)
			{
				if (this.swigCPtr.Handle != IntPtr.Zero)
				{
					if (this.swigCMemOwn)
					{
						this.swigCMemOwn = false;
						MothershipApiPINVOKE.delete_MothershipApiClient_MothershipInflightRequest(this.swigCPtr);
					}
					this.swigCPtr = new HandleRef(null, IntPtr.Zero);
				}
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06004742 RID: 18242 RVA: 0x00076FDC File Offset: 0x000751DC
		// (set) Token: 0x06004741 RID: 18241 RVA: 0x00076FBC File Offset: 0x000751BC
		public SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequest_t InternalRequest
		{
			get
			{
				IntPtr intPtr = MothershipApiPINVOKE.MothershipApiClient_MothershipInflightRequest_InternalRequest_get(this.swigCPtr);
				SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequest_t result = (intPtr == IntPtr.Zero) ? null : new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequest_t(intPtr, false);
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
				return result;
			}
			set
			{
				MothershipApiPINVOKE.MothershipApiClient_MothershipInflightRequest_InternalRequest_set(this.swigCPtr, SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequest_t.getCPtr(value));
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06004744 RID: 18244 RVA: 0x0007703C File Offset: 0x0007523C
		// (set) Token: 0x06004743 RID: 18243 RVA: 0x00077019 File Offset: 0x00075219
		public SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t HttpRequest
		{
			get
			{
				IntPtr intPtr = MothershipApiPINVOKE.MothershipApiClient_MothershipInflightRequest_HttpRequest_get(this.swigCPtr);
				SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = (intPtr == IntPtr.Zero) ? null : new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(intPtr, false);
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
				return result;
			}
			set
			{
				MothershipApiPINVOKE.MothershipApiClient_MothershipInflightRequest_HttpRequest_set(this.swigCPtr, SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t.getCPtr(value));
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06004746 RID: 18246 RVA: 0x0007709C File Offset: 0x0007529C
		// (set) Token: 0x06004745 RID: 18245 RVA: 0x00077079 File Offset: 0x00075279
		public SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequestCompleteDelegateWrapper_t CallbackWrapper
		{
			get
			{
				IntPtr intPtr = MothershipApiPINVOKE.MothershipApiClient_MothershipInflightRequest_CallbackWrapper_get(this.swigCPtr);
				SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequestCompleteDelegateWrapper_t result = (intPtr == IntPtr.Zero) ? null : new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequestCompleteDelegateWrapper_t(intPtr, false);
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
				return result;
			}
			set
			{
				MothershipApiPINVOKE.MothershipApiClient_MothershipInflightRequest_CallbackWrapper_set(this.swigCPtr, SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequestCompleteDelegateWrapper_t.getCPtr(value));
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06004748 RID: 18248 RVA: 0x000770FC File Offset: 0x000752FC
		// (set) Token: 0x06004747 RID: 18247 RVA: 0x000770D9 File Offset: 0x000752D9
		public SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipResponse_t ResponseInstance
		{
			get
			{
				IntPtr intPtr = MothershipApiPINVOKE.MothershipApiClient_MothershipInflightRequest_ResponseInstance_get(this.swigCPtr);
				SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipResponse_t result = (intPtr == IntPtr.Zero) ? null : new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipResponse_t(intPtr, false);
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
				return result;
			}
			set
			{
				MothershipApiPINVOKE.MothershipApiClient_MothershipInflightRequest_ResponseInstance_set(this.swigCPtr, SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipResponse_t.getCPtr(value));
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x0600474A RID: 18250 RVA: 0x00077154 File Offset: 0x00075354
		// (set) Token: 0x06004749 RID: 18249 RVA: 0x00077139 File Offset: 0x00075339
		public int retryCount
		{
			get
			{
				int result = MothershipApiPINVOKE.MothershipApiClient_MothershipInflightRequest_retryCount_get(this.swigCPtr);
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
				return result;
			}
			set
			{
				MothershipApiPINVOKE.MothershipApiClient_MothershipInflightRequest_retryCount_set(this.swigCPtr, value);
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x0600474C RID: 18252 RVA: 0x00077189 File Offset: 0x00075389
		// (set) Token: 0x0600474B RID: 18251 RVA: 0x0007716E File Offset: 0x0007536E
		public float retryTime
		{
			get
			{
				float result = MothershipApiPINVOKE.MothershipApiClient_MothershipInflightRequest_retryTime_get(this.swigCPtr);
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
				return result;
			}
			set
			{
				MothershipApiPINVOKE.MothershipApiClient_MothershipInflightRequest_retryTime_set(this.swigCPtr, value);
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x0600474E RID: 18254 RVA: 0x000771BE File Offset: 0x000753BE
		// (set) Token: 0x0600474D RID: 18253 RVA: 0x000771A3 File Offset: 0x000753A3
		public string playerId
		{
			get
			{
				string result = MothershipApiPINVOKE.MothershipApiClient_MothershipInflightRequest_playerId_get(this.swigCPtr);
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
				return result;
			}
			set
			{
				MothershipApiPINVOKE.MothershipApiClient_MothershipInflightRequest_playerId_set(this.swigCPtr, value);
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
			}
		}

		// Token: 0x0600474F RID: 18255 RVA: 0x000771D8 File Offset: 0x000753D8
		public MothershipInflightRequest() : this(MothershipApiPINVOKE.new_MothershipApiClient_MothershipInflightRequest(), true)
		{
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}

		// Token: 0x040006D0 RID: 1744
		private HandleRef swigCPtr;

		// Token: 0x040006D1 RID: 1745
		protected bool swigCMemOwn;
	}

	// Token: 0x02000389 RID: 905
	public class MothershipActiveWebSocketInfo : IDisposable
	{
		// Token: 0x06004750 RID: 18256 RVA: 0x000771F3 File Offset: 0x000753F3
		internal MothershipActiveWebSocketInfo(IntPtr cPtr, bool cMemoryOwn)
		{
			this.swigCMemOwn = cMemoryOwn;
			this.swigCPtr = new HandleRef(this, cPtr);
		}

		// Token: 0x06004751 RID: 18257 RVA: 0x0007720F File Offset: 0x0007540F
		internal static HandleRef getCPtr(MothershipApiClient.MothershipActiveWebSocketInfo obj)
		{
			if (obj != null)
			{
				return obj.swigCPtr;
			}
			return new HandleRef(null, IntPtr.Zero);
		}

		// Token: 0x06004752 RID: 18258 RVA: 0x00077226 File Offset: 0x00075426
		internal static HandleRef swigRelease(MothershipApiClient.MothershipActiveWebSocketInfo obj)
		{
			if (obj == null)
			{
				return new HandleRef(null, IntPtr.Zero);
			}
			if (!obj.swigCMemOwn)
			{
				throw new ApplicationException("Cannot release ownership as memory is not owned");
			}
			HandleRef result = obj.swigCPtr;
			obj.swigCMemOwn = false;
			obj.Dispose();
			return result;
		}

		// Token: 0x06004753 RID: 18259 RVA: 0x00077260 File Offset: 0x00075460
		~MothershipActiveWebSocketInfo()
		{
			this.Dispose(false);
		}

		// Token: 0x06004754 RID: 18260 RVA: 0x00077290 File Offset: 0x00075490
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06004755 RID: 18261 RVA: 0x000772A0 File Offset: 0x000754A0
		protected virtual void Dispose(bool disposing)
		{
			lock (this)
			{
				if (this.swigCPtr.Handle != IntPtr.Zero)
				{
					if (this.swigCMemOwn)
					{
						this.swigCMemOwn = false;
						MothershipApiPINVOKE.delete_MothershipApiClient_MothershipActiveWebSocketInfo(this.swigCPtr);
					}
					this.swigCPtr = new HandleRef(null, IntPtr.Zero);
				}
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06004757 RID: 18263 RVA: 0x00077333 File Offset: 0x00075533
		// (set) Token: 0x06004756 RID: 18262 RVA: 0x00077318 File Offset: 0x00075518
		public MothershipApiClient.WebSocketStatus Status
		{
			get
			{
				MothershipApiClient.WebSocketStatus result = (MothershipApiClient.WebSocketStatus)MothershipApiPINVOKE.MothershipApiClient_MothershipActiveWebSocketInfo_Status_get(this.swigCPtr);
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
				return result;
			}
			set
			{
				MothershipApiPINVOKE.MothershipApiClient_MothershipActiveWebSocketInfo_Status_set(this.swigCPtr, (int)value);
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06004759 RID: 18265 RVA: 0x00077370 File Offset: 0x00075570
		// (set) Token: 0x06004758 RID: 18264 RVA: 0x0007734D File Offset: 0x0007554D
		public SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipOpenWebSocketEventArgs_t InitialRequest
		{
			get
			{
				IntPtr intPtr = MothershipApiPINVOKE.MothershipApiClient_MothershipActiveWebSocketInfo_InitialRequest_get(this.swigCPtr);
				SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipOpenWebSocketEventArgs_t result = (intPtr == IntPtr.Zero) ? null : new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipOpenWebSocketEventArgs_t(intPtr, false);
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
				return result;
			}
			set
			{
				MothershipApiPINVOKE.MothershipApiClient_MothershipActiveWebSocketInfo_InitialRequest_set(this.swigCPtr, SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipOpenWebSocketEventArgs_t.getCPtr(value));
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x0600475B RID: 18267 RVA: 0x000773D0 File Offset: 0x000755D0
		// (set) Token: 0x0600475A RID: 18266 RVA: 0x000773AD File Offset: 0x000755AD
		public SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipWebSocketMessageDelegateWrapper_t CallbackWrapper
		{
			get
			{
				IntPtr intPtr = MothershipApiPINVOKE.MothershipApiClient_MothershipActiveWebSocketInfo_CallbackWrapper_get(this.swigCPtr);
				SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipWebSocketMessageDelegateWrapper_t result = (intPtr == IntPtr.Zero) ? null : new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipWebSocketMessageDelegateWrapper_t(intPtr, false);
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
				return result;
			}
			set
			{
				MothershipApiPINVOKE.MothershipApiClient_MothershipActiveWebSocketInfo_CallbackWrapper_set(this.swigCPtr, SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipWebSocketMessageDelegateWrapper_t.getCPtr(value));
				if (MothershipApiPINVOKE.SWIGPendingException.Pending)
				{
					throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
				}
			}
		}

		// Token: 0x0600475C RID: 18268 RVA: 0x0007740D File Offset: 0x0007560D
		public MothershipActiveWebSocketInfo() : this(MothershipApiPINVOKE.new_MothershipApiClient_MothershipActiveWebSocketInfo(), true)
		{
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}

		// Token: 0x040006D2 RID: 1746
		private HandleRef swigCPtr;

		// Token: 0x040006D3 RID: 1747
		protected bool swigCMemOwn;
	}

	// Token: 0x0200038A RID: 906
	public enum WebSocketStatus
	{
		// Token: 0x040006D5 RID: 1749
		INACTIVE,
		// Token: 0x040006D6 RID: 1750
		ACTIVE,
		// Token: 0x040006D7 RID: 1751
		CLOSING
	}
}
