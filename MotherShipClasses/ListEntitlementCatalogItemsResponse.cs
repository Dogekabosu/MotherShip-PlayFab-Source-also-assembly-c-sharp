using System;
using System.Runtime.InteropServices;

// Token: 0x0200012C RID: 300
public class ListEntitlementCatalogItemsResponse : MothershipResponse
{
	// Token: 0x06000E1A RID: 3610 RVA: 0x0002C4ED File Offset: 0x0002A6ED
	internal ListEntitlementCatalogItemsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListEntitlementCatalogItemsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000E1B RID: 3611 RVA: 0x0002C509 File Offset: 0x0002A709
	internal static HandleRef getCPtr(ListEntitlementCatalogItemsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000E1C RID: 3612 RVA: 0x0002C520 File Offset: 0x0002A720
	internal static HandleRef swigRelease(ListEntitlementCatalogItemsResponse obj)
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

	// Token: 0x06000E1D RID: 3613 RVA: 0x0002C558 File Offset: 0x0002A758
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListEntitlementCatalogItemsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000E1E RID: 3614 RVA: 0x0002C5D8 File Offset: 0x0002A7D8
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListEntitlementCatalogItemsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000E1F RID: 3615 RVA: 0x0002C5F4 File Offset: 0x0002A7F4
	public static ListEntitlementCatalogItemsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListEntitlementCatalogItemsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListEntitlementCatalogItemsResponse result = (intPtr == IntPtr.Zero) ? null : new ListEntitlementCatalogItemsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170001F9 RID: 505
	// (get) Token: 0x06000E21 RID: 3617 RVA: 0x0002C654 File Offset: 0x0002A854
	// (set) Token: 0x06000E20 RID: 3616 RVA: 0x0002C631 File Offset: 0x0002A831
	public ListEntitlementResultsVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListEntitlementCatalogItemsResponse_Results_get(this.swigCPtr);
			ListEntitlementResultsVector result = (intPtr == IntPtr.Zero) ? null : new ListEntitlementResultsVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListEntitlementCatalogItemsResponse_Results_set(this.swigCPtr, ListEntitlementResultsVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000E22 RID: 3618 RVA: 0x0002C691 File Offset: 0x0002A891
	public ListEntitlementCatalogItemsResponse() : this(MothershipApiPINVOKE.new_ListEntitlementCatalogItemsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002BD RID: 701
	private HandleRef swigCPtr;
}
