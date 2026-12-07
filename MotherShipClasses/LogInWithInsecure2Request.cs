using System;
using System.Runtime.InteropServices;

// Token: 0x02000175 RID: 373
public class LogInWithInsecure2Request : LoginRequest
{
	// Token: 0x060011AC RID: 4524 RVA: 0x000370D9 File Offset: 0x000352D9
	internal LogInWithInsecure2Request(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.LogInWithInsecure2Request_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060011AD RID: 4525 RVA: 0x000370F5 File Offset: 0x000352F5
	internal static HandleRef getCPtr(LogInWithInsecure2Request obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x0003710C File Offset: 0x0003530C
	internal static HandleRef swigRelease(LogInWithInsecure2Request obj)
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

	// Token: 0x060011AF RID: 4527 RVA: 0x00037144 File Offset: 0x00035344
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LogInWithInsecure2Request(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000278 RID: 632
	// (get) Token: 0x060011B1 RID: 4529 RVA: 0x000371DF File Offset: 0x000353DF
	// (set) Token: 0x060011B0 RID: 4528 RVA: 0x000371C4 File Offset: 0x000353C4
	public string username
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithInsecure2Request_username_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithInsecure2Request_username_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000279 RID: 633
	// (get) Token: 0x060011B3 RID: 4531 RVA: 0x00037214 File Offset: 0x00035414
	// (set) Token: 0x060011B2 RID: 4530 RVA: 0x000371F9 File Offset: 0x000353F9
	public string accountId
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithInsecure2Request_accountId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithInsecure2Request_accountId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x0003722E File Offset: 0x0003542E
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.LogInWithInsecure2Request_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060011B5 RID: 4533 RVA: 0x0003724E File Offset: 0x0003544E
	public LogInWithInsecure2Request() : this(MothershipApiPINVOKE.new_LogInWithInsecure2Request(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400035A RID: 858
	private HandleRef swigCPtr;
}
