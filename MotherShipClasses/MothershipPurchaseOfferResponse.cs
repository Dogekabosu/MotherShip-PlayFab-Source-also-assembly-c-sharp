using System;
using System.Runtime.InteropServices;

// Token: 0x020001AE RID: 430
public class MothershipPurchaseOfferResponse : MothershipResponse
{
	// Token: 0x060031AB RID: 12715 RVA: 0x00042206 File Offset: 0x00040406
	internal MothershipPurchaseOfferResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipPurchaseOfferResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060031AC RID: 12716 RVA: 0x00042222 File Offset: 0x00040422
	internal static HandleRef getCPtr(MothershipPurchaseOfferResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060031AD RID: 12717 RVA: 0x00042239 File Offset: 0x00040439
	internal static HandleRef swigRelease(MothershipPurchaseOfferResponse obj)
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

	// Token: 0x060031AE RID: 12718 RVA: 0x00042270 File Offset: 0x00040470
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipPurchaseOfferResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060031AF RID: 12719 RVA: 0x000422F0 File Offset: 0x000404F0
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipPurchaseOfferResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060031B0 RID: 12720 RVA: 0x0004230C File Offset: 0x0004050C
	public static MothershipPurchaseOfferResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.MothershipPurchaseOfferResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		MothershipPurchaseOfferResponse result = (intPtr == IntPtr.Zero) ? null : new MothershipPurchaseOfferResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000366 RID: 870
	// (get) Token: 0x060031B2 RID: 12722 RVA: 0x0004236C File Offset: 0x0004056C
	// (set) Token: 0x060031B1 RID: 12721 RVA: 0x00042349 File Offset: 0x00040549
	public PurchaseChangesMap Changes
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipPurchaseOfferResponse_Changes_get(this.swigCPtr);
			PurchaseChangesMap result = (intPtr == IntPtr.Zero) ? null : new PurchaseChangesMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseOfferResponse_Changes_set(this.swigCPtr, PurchaseChangesMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060031B3 RID: 12723 RVA: 0x000423A9 File Offset: 0x000405A9
	public MothershipPurchaseOfferResponse() : this(MothershipApiPINVOKE.new_MothershipPurchaseOfferResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003E0 RID: 992
	private HandleRef swigCPtr;
}
