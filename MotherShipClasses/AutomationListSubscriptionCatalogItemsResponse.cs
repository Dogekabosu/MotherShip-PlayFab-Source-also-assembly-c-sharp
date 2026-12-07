using System;
using System.Runtime.InteropServices;

// Token: 0x0200001C RID: 28
public class AutomationListSubscriptionCatalogItemsResponse : MothershipResponse
{
	// Token: 0x060001D5 RID: 469 RVA: 0x00006E79 File Offset: 0x00005079
	internal AutomationListSubscriptionCatalogItemsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AutomationListSubscriptionCatalogItemsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00006E95 File Offset: 0x00005095
	internal static HandleRef getCPtr(AutomationListSubscriptionCatalogItemsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x00006EAC File Offset: 0x000050AC
	internal static HandleRef swigRelease(AutomationListSubscriptionCatalogItemsResponse obj)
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

	// Token: 0x060001D8 RID: 472 RVA: 0x00006EE4 File Offset: 0x000050E4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AutomationListSubscriptionCatalogItemsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000045 RID: 69
	// (get) Token: 0x060001DA RID: 474 RVA: 0x00006F84 File Offset: 0x00005184
	// (set) Token: 0x060001D9 RID: 473 RVA: 0x00006F64 File Offset: 0x00005164
	public SubscriptionCatalogItemVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.AutomationListSubscriptionCatalogItemsResponse_Results_get(this.swigCPtr);
			SubscriptionCatalogItemVector result = (intPtr == IntPtr.Zero) ? null : new SubscriptionCatalogItemVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AutomationListSubscriptionCatalogItemsResponse_Results_set(this.swigCPtr, SubscriptionCatalogItemVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060001DB RID: 475 RVA: 0x00006FC1 File Offset: 0x000051C1
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.AutomationListSubscriptionCatalogItemsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060001DC RID: 476 RVA: 0x00006FDC File Offset: 0x000051DC
	public static AutomationListSubscriptionCatalogItemsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.AutomationListSubscriptionCatalogItemsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		AutomationListSubscriptionCatalogItemsResponse result = (intPtr == IntPtr.Zero) ? null : new AutomationListSubscriptionCatalogItemsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060001DD RID: 477 RVA: 0x00007019 File Offset: 0x00005219
	public AutomationListSubscriptionCatalogItemsResponse() : this(MothershipApiPINVOKE.new_AutomationListSubscriptionCatalogItemsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000046 RID: 70
	private HandleRef swigCPtr;
}
