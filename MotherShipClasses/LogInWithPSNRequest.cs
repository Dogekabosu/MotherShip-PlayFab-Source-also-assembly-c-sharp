using System;
using System.Runtime.InteropServices;

// Token: 0x02000177 RID: 375
public class LogInWithPSNRequest : LoginRequest
{
	// Token: 0x060011C0 RID: 4544 RVA: 0x000373F9 File Offset: 0x000355F9
	internal LogInWithPSNRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.LogInWithPSNRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060011C1 RID: 4545 RVA: 0x00037415 File Offset: 0x00035615
	internal static HandleRef getCPtr(LogInWithPSNRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060011C2 RID: 4546 RVA: 0x0003742C File Offset: 0x0003562C
	internal static HandleRef swigRelease(LogInWithPSNRequest obj)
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

	// Token: 0x060011C3 RID: 4547 RVA: 0x00037464 File Offset: 0x00035664
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LogInWithPSNRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700027C RID: 636
	// (get) Token: 0x060011C5 RID: 4549 RVA: 0x000374FF File Offset: 0x000356FF
	// (set) Token: 0x060011C4 RID: 4548 RVA: 0x000374E4 File Offset: 0x000356E4
	public string AuthorizationCode
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithPSNRequest_AuthorizationCode_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithPSNRequest_AuthorizationCode_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060011C6 RID: 4550 RVA: 0x00037519 File Offset: 0x00035719
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.LogInWithPSNRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060011C7 RID: 4551 RVA: 0x00037539 File Offset: 0x00035739
	public LogInWithPSNRequest() : this(MothershipApiPINVOKE.new_LogInWithPSNRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400035C RID: 860
	private HandleRef swigCPtr;
}
