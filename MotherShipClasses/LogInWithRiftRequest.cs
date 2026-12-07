using System;
using System.Runtime.InteropServices;

// Token: 0x02000179 RID: 377
public class LogInWithRiftRequest : LoginRequest
{
	// Token: 0x060011D2 RID: 4562 RVA: 0x000376E5 File Offset: 0x000358E5
	internal LogInWithRiftRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.LogInWithRiftRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060011D3 RID: 4563 RVA: 0x00037701 File Offset: 0x00035901
	internal static HandleRef getCPtr(LogInWithRiftRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060011D4 RID: 4564 RVA: 0x00037718 File Offset: 0x00035918
	internal static HandleRef swigRelease(LogInWithRiftRequest obj)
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

	// Token: 0x060011D5 RID: 4565 RVA: 0x00037750 File Offset: 0x00035950
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LogInWithRiftRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700027F RID: 639
	// (get) Token: 0x060011D7 RID: 4567 RVA: 0x000377EB File Offset: 0x000359EB
	// (set) Token: 0x060011D6 RID: 4566 RVA: 0x000377D0 File Offset: 0x000359D0
	public string nonce
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithRiftRequest_nonce_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithRiftRequest_nonce_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000280 RID: 640
	// (get) Token: 0x060011D9 RID: 4569 RVA: 0x00037820 File Offset: 0x00035A20
	// (set) Token: 0x060011D8 RID: 4568 RVA: 0x00037805 File Offset: 0x00035A05
	public string userId
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithRiftRequest_userId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithRiftRequest_userId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060011DA RID: 4570 RVA: 0x0003783A File Offset: 0x00035A3A
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.LogInWithRiftRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060011DB RID: 4571 RVA: 0x0003785A File Offset: 0x00035A5A
	public LogInWithRiftRequest() : this(MothershipApiPINVOKE.new_LogInWithRiftRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400035E RID: 862
	private HandleRef swigCPtr;
}
