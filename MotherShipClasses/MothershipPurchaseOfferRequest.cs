using System;
using System.Runtime.InteropServices;

// Token: 0x020001AD RID: 429
public class MothershipPurchaseOfferRequest : MothershipRequest
{
	// Token: 0x0600319F RID: 12703 RVA: 0x00042040 File Offset: 0x00040240
	internal MothershipPurchaseOfferRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipPurchaseOfferRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060031A0 RID: 12704 RVA: 0x0004205C File Offset: 0x0004025C
	internal static HandleRef getCPtr(MothershipPurchaseOfferRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060031A1 RID: 12705 RVA: 0x00042073 File Offset: 0x00040273
	internal static HandleRef swigRelease(MothershipPurchaseOfferRequest obj)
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

	// Token: 0x060031A2 RID: 12706 RVA: 0x000420AC File Offset: 0x000402AC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipPurchaseOfferRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060031A3 RID: 12707 RVA: 0x0004212C File Offset: 0x0004032C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.MothershipPurchaseOfferRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000363 RID: 867
	// (get) Token: 0x060031A5 RID: 12709 RVA: 0x00042167 File Offset: 0x00040367
	// (set) Token: 0x060031A4 RID: 12708 RVA: 0x0004214C File Offset: 0x0004034C
	public string OfferId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPurchaseOfferRequest_OfferId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseOfferRequest_OfferId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000364 RID: 868
	// (get) Token: 0x060031A7 RID: 12711 RVA: 0x0004219C File Offset: 0x0004039C
	// (set) Token: 0x060031A6 RID: 12710 RVA: 0x00042181 File Offset: 0x00040381
	public string OfferDisplayId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPurchaseOfferRequest_OfferDisplayId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseOfferRequest_OfferDisplayId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000365 RID: 869
	// (get) Token: 0x060031A9 RID: 12713 RVA: 0x000421D1 File Offset: 0x000403D1
	// (set) Token: 0x060031A8 RID: 12712 RVA: 0x000421B6 File Offset: 0x000403B6
	public int OfferDisplayIndex
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipPurchaseOfferRequest_OfferDisplayIndex_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseOfferRequest_OfferDisplayIndex_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060031AA RID: 12714 RVA: 0x000421EB File Offset: 0x000403EB
	public MothershipPurchaseOfferRequest() : this(MothershipApiPINVOKE.new_MothershipPurchaseOfferRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003DF RID: 991
	private HandleRef swigCPtr;
}
