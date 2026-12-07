using System;
using System.Runtime.InteropServices;

// Token: 0x02000174 RID: 372
public class LogInWithGoogleRequest : LoginRequest
{
	// Token: 0x060011A2 RID: 4514 RVA: 0x00036F49 File Offset: 0x00035149
	internal LogInWithGoogleRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.LogInWithGoogleRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060011A3 RID: 4515 RVA: 0x00036F65 File Offset: 0x00035165
	internal static HandleRef getCPtr(LogInWithGoogleRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060011A4 RID: 4516 RVA: 0x00036F7C File Offset: 0x0003517C
	internal static HandleRef swigRelease(LogInWithGoogleRequest obj)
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

	// Token: 0x060011A5 RID: 4517 RVA: 0x00036FB4 File Offset: 0x000351B4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LogInWithGoogleRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000276 RID: 630
	// (get) Token: 0x060011A7 RID: 4519 RVA: 0x0003704F File Offset: 0x0003524F
	// (set) Token: 0x060011A6 RID: 4518 RVA: 0x00037034 File Offset: 0x00035234
	public string Token
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithGoogleRequest_Token_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithGoogleRequest_Token_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000277 RID: 631
	// (get) Token: 0x060011A9 RID: 4521 RVA: 0x00037084 File Offset: 0x00035284
	// (set) Token: 0x060011A8 RID: 4520 RVA: 0x00037069 File Offset: 0x00035269
	public string UserId
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithGoogleRequest_UserId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithGoogleRequest_UserId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060011AA RID: 4522 RVA: 0x0003709E File Offset: 0x0003529E
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.LogInWithGoogleRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060011AB RID: 4523 RVA: 0x000370BE File Offset: 0x000352BE
	public LogInWithGoogleRequest() : this(MothershipApiPINVOKE.new_LogInWithGoogleRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000359 RID: 857
	private HandleRef swigCPtr;
}
