using System;
using System.Runtime.InteropServices;

// Token: 0x020000AB RID: 171
public class FinalizeGooglePurchaseRequest : MothershipRequest
{
	// Token: 0x060007FC RID: 2044 RVA: 0x00019E93 File Offset: 0x00018093
	internal FinalizeGooglePurchaseRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeGooglePurchaseRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060007FD RID: 2045 RVA: 0x00019EAF File Offset: 0x000180AF
	internal static HandleRef getCPtr(FinalizeGooglePurchaseRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060007FE RID: 2046 RVA: 0x00019EC6 File Offset: 0x000180C6
	internal static HandleRef swigRelease(FinalizeGooglePurchaseRequest obj)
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

	// Token: 0x060007FF RID: 2047 RVA: 0x00019F00 File Offset: 0x00018100
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeGooglePurchaseRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000800 RID: 2048 RVA: 0x00019F80 File Offset: 0x00018180
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.FinalizeGooglePurchaseRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000130 RID: 304
	// (get) Token: 0x06000802 RID: 2050 RVA: 0x00019FBB File Offset: 0x000181BB
	// (set) Token: 0x06000801 RID: 2049 RVA: 0x00019FA0 File Offset: 0x000181A0
	public string PurchaseToken
	{
		get
		{
			string result = MothershipApiPINVOKE.FinalizeGooglePurchaseRequest_PurchaseToken_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.FinalizeGooglePurchaseRequest_PurchaseToken_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000803 RID: 2051 RVA: 0x00019FD5 File Offset: 0x000181D5
	public FinalizeGooglePurchaseRequest() : this(MothershipApiPINVOKE.new_FinalizeGooglePurchaseRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000196 RID: 406
	private HandleRef swigCPtr;
}
