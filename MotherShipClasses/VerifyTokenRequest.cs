using System;
using System.Runtime.InteropServices;

// Token: 0x020002CD RID: 717
public class VerifyTokenRequest : MothershipRequest
{
	// Token: 0x0600440C RID: 17420 RVA: 0x000726F3 File Offset: 0x000708F3
	internal VerifyTokenRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.VerifyTokenRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600440D RID: 17421 RVA: 0x0007270F File Offset: 0x0007090F
	internal static HandleRef getCPtr(VerifyTokenRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600440E RID: 17422 RVA: 0x00072726 File Offset: 0x00070926
	internal static HandleRef swigRelease(VerifyTokenRequest obj)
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

	// Token: 0x0600440F RID: 17423 RVA: 0x00072760 File Offset: 0x00070960
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_VerifyTokenRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000675 RID: 1653
	// (get) Token: 0x06004411 RID: 17425 RVA: 0x000727FB File Offset: 0x000709FB
	// (set) Token: 0x06004410 RID: 17424 RVA: 0x000727E0 File Offset: 0x000709E0
	public string playerId
	{
		get
		{
			string result = MothershipApiPINVOKE.VerifyTokenRequest_playerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.VerifyTokenRequest_playerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000676 RID: 1654
	// (get) Token: 0x06004413 RID: 17427 RVA: 0x00072830 File Offset: 0x00070A30
	// (set) Token: 0x06004412 RID: 17426 RVA: 0x00072815 File Offset: 0x00070A15
	public string token
	{
		get
		{
			string result = MothershipApiPINVOKE.VerifyTokenRequest_token_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.VerifyTokenRequest_token_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004414 RID: 17428 RVA: 0x0007284A File Offset: 0x00070A4A
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.VerifyTokenRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004415 RID: 17429 RVA: 0x0007286A File Offset: 0x00070A6A
	public VerifyTokenRequest() : this(MothershipApiPINVOKE.new_VerifyTokenRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000626 RID: 1574
	private HandleRef swigCPtr;
}
