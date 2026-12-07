using System;
using System.Runtime.InteropServices;

// Token: 0x02000043 RID: 67
public class CreateEntitlementCatalogItemResponse : MothershipResponse
{
	// Token: 0x06000388 RID: 904 RVA: 0x0000C2EC File Offset: 0x0000A4EC
	internal CreateEntitlementCatalogItemResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateEntitlementCatalogItemResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000389 RID: 905 RVA: 0x0000C308 File Offset: 0x0000A508
	internal static HandleRef getCPtr(CreateEntitlementCatalogItemResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600038A RID: 906 RVA: 0x0000C31F File Offset: 0x0000A51F
	internal static HandleRef swigRelease(CreateEntitlementCatalogItemResponse obj)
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

	// Token: 0x0600038B RID: 907 RVA: 0x0000C358 File Offset: 0x0000A558
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateEntitlementCatalogItemResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600038C RID: 908 RVA: 0x0000C3D8 File Offset: 0x0000A5D8
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.CreateEntitlementCatalogItemResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600038D RID: 909 RVA: 0x0000C3F4 File Offset: 0x0000A5F4
	public static CreateEntitlementCatalogItemResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.CreateEntitlementCatalogItemResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		CreateEntitlementCatalogItemResponse result = (intPtr == IntPtr.Zero) ? null : new CreateEntitlementCatalogItemResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700007B RID: 123
	// (get) Token: 0x0600038F RID: 911 RVA: 0x0000C454 File Offset: 0x0000A654
	// (set) Token: 0x0600038E RID: 910 RVA: 0x0000C431 File Offset: 0x0000A631
	public MothershipEntitlementCatalogItem catalogItem
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.CreateEntitlementCatalogItemResponse_catalogItem_get(this.swigCPtr);
			MothershipEntitlementCatalogItem result = (intPtr == IntPtr.Zero) ? null : new MothershipEntitlementCatalogItem(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateEntitlementCatalogItemResponse_catalogItem_set(this.swigCPtr, MothershipEntitlementCatalogItem.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000390 RID: 912 RVA: 0x0000C491 File Offset: 0x0000A691
	public CreateEntitlementCatalogItemResponse() : this(MothershipApiPINVOKE.new_CreateEntitlementCatalogItemResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000099 RID: 153
	private HandleRef swigCPtr;
}
