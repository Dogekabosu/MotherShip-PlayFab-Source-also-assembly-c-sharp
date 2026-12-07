using System;
using System.Runtime.InteropServices;

// Token: 0x02000176 RID: 374
public class LogInWithInsecureRequest : LoginRequest
{
	// Token: 0x060011B6 RID: 4534 RVA: 0x00037269 File Offset: 0x00035469
	internal LogInWithInsecureRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.LogInWithInsecureRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060011B7 RID: 4535 RVA: 0x00037285 File Offset: 0x00035485
	internal static HandleRef getCPtr(LogInWithInsecureRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x0003729C File Offset: 0x0003549C
	internal static HandleRef swigRelease(LogInWithInsecureRequest obj)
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

	// Token: 0x060011B9 RID: 4537 RVA: 0x000372D4 File Offset: 0x000354D4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LogInWithInsecureRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700027A RID: 634
	// (get) Token: 0x060011BB RID: 4539 RVA: 0x0003736F File Offset: 0x0003556F
	// (set) Token: 0x060011BA RID: 4538 RVA: 0x00037354 File Offset: 0x00035554
	public string username
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithInsecureRequest_username_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithInsecureRequest_username_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700027B RID: 635
	// (get) Token: 0x060011BD RID: 4541 RVA: 0x000373A4 File Offset: 0x000355A4
	// (set) Token: 0x060011BC RID: 4540 RVA: 0x00037389 File Offset: 0x00035589
	public string accountId
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithInsecureRequest_accountId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithInsecureRequest_accountId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060011BE RID: 4542 RVA: 0x000373BE File Offset: 0x000355BE
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.LogInWithInsecureRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060011BF RID: 4543 RVA: 0x000373DE File Offset: 0x000355DE
	public LogInWithInsecureRequest() : this(MothershipApiPINVOKE.new_LogInWithInsecureRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400035B RID: 859
	private HandleRef swigCPtr;
}
