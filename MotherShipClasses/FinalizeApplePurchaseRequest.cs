using System;
using System.Runtime.InteropServices;

// Token: 0x020000A7 RID: 167
public class FinalizeApplePurchaseRequest : MothershipRequest
{
	// Token: 0x060007DB RID: 2011 RVA: 0x000197AB File Offset: 0x000179AB
	internal FinalizeApplePurchaseRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeApplePurchaseRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060007DC RID: 2012 RVA: 0x000197C7 File Offset: 0x000179C7
	internal static HandleRef getCPtr(FinalizeApplePurchaseRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060007DD RID: 2013 RVA: 0x000197DE File Offset: 0x000179DE
	internal static HandleRef swigRelease(FinalizeApplePurchaseRequest obj)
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

	// Token: 0x060007DE RID: 2014 RVA: 0x00019818 File Offset: 0x00017A18
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeApplePurchaseRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x00019898 File Offset: 0x00017A98
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.FinalizeApplePurchaseRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700012E RID: 302
	// (get) Token: 0x060007E1 RID: 2017 RVA: 0x000198D3 File Offset: 0x00017AD3
	// (set) Token: 0x060007E0 RID: 2016 RVA: 0x000198B8 File Offset: 0x00017AB8
	public string AppleTransactionId
	{
		get
		{
			string result = MothershipApiPINVOKE.FinalizeApplePurchaseRequest_AppleTransactionId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.FinalizeApplePurchaseRequest_AppleTransactionId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060007E2 RID: 2018 RVA: 0x000198ED File Offset: 0x00017AED
	public FinalizeApplePurchaseRequest() : this(MothershipApiPINVOKE.new_FinalizeApplePurchaseRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400018F RID: 399
	private HandleRef swigCPtr;
}
