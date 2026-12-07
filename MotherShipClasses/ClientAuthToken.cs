using System;
using System.Runtime.InteropServices;

// Token: 0x0200002B RID: 43
public class ClientAuthToken : IDisposable
{
	// Token: 0x06000260 RID: 608 RVA: 0x00008A27 File Offset: 0x00006C27
	internal ClientAuthToken(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00008A43 File Offset: 0x00006C43
	internal static HandleRef getCPtr(ClientAuthToken obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000262 RID: 610 RVA: 0x00008A5A File Offset: 0x00006C5A
	internal static HandleRef swigRelease(ClientAuthToken obj)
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

	// Token: 0x06000263 RID: 611 RVA: 0x00008A94 File Offset: 0x00006C94
	~ClientAuthToken()
	{
		this.Dispose(false);
	}

	// Token: 0x06000264 RID: 612 RVA: 0x00008AC4 File Offset: 0x00006CC4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000265 RID: 613 RVA: 0x00008AD4 File Offset: 0x00006CD4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ClientAuthToken(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000054 RID: 84
	// (get) Token: 0x06000267 RID: 615 RVA: 0x00008B67 File Offset: 0x00006D67
	// (set) Token: 0x06000266 RID: 614 RVA: 0x00008B4C File Offset: 0x00006D4C
	public string Token
	{
		get
		{
			string result = MothershipApiPINVOKE.ClientAuthToken_Token_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ClientAuthToken_Token_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000055 RID: 85
	// (get) Token: 0x06000269 RID: 617 RVA: 0x00008B9C File Offset: 0x00006D9C
	// (set) Token: 0x06000268 RID: 616 RVA: 0x00008B81 File Offset: 0x00006D81
	public long ClientTimeOffset
	{
		get
		{
			long result = MothershipApiPINVOKE.ClientAuthToken_ClientTimeOffset_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ClientAuthToken_ClientTimeOffset_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000056 RID: 86
	// (get) Token: 0x0600026B RID: 619 RVA: 0x00008BD1 File Offset: 0x00006DD1
	// (set) Token: 0x0600026A RID: 618 RVA: 0x00008BB6 File Offset: 0x00006DB6
	public long ExpirationTime
	{
		get
		{
			long result = MothershipApiPINVOKE.ClientAuthToken_ExpirationTime_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ClientAuthToken_ExpirationTime_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x0600026D RID: 621 RVA: 0x00008C06 File Offset: 0x00006E06
	// (set) Token: 0x0600026C RID: 620 RVA: 0x00008BEB File Offset: 0x00006DEB
	public long LastRefreshRequestTime
	{
		get
		{
			long result = MothershipApiPINVOKE.ClientAuthToken_LastRefreshRequestTime_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ClientAuthToken_LastRefreshRequestTime_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600026E RID: 622 RVA: 0x00008C20 File Offset: 0x00006E20
	public long GetServerTime(long nowMs)
	{
		long result = MothershipApiPINVOKE.ClientAuthToken_GetServerTime(this.swigCPtr, nowMs);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600026F RID: 623 RVA: 0x00008C3B File Offset: 0x00006E3B
	public bool IsExpired(long nowMs)
	{
		bool result = MothershipApiPINVOKE.ClientAuthToken_IsExpired(this.swigCPtr, nowMs);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000270 RID: 624 RVA: 0x00008C56 File Offset: 0x00006E56
	public bool HasRefreshCooldownElapsed(long nowMs)
	{
		bool result = MothershipApiPINVOKE.ClientAuthToken_HasRefreshCooldownElapsed(this.swigCPtr, nowMs);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000271 RID: 625 RVA: 0x00008C71 File Offset: 0x00006E71
	public ClientAuthToken() : this(MothershipApiPINVOKE.new_ClientAuthToken(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000060 RID: 96
	private HandleRef swigCPtr;

	// Token: 0x04000061 RID: 97
	protected bool swigCMemOwn;
}
