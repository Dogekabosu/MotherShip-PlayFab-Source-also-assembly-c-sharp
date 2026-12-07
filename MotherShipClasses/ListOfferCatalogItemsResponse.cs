using System;
using System.Runtime.InteropServices;

// Token: 0x02000147 RID: 327
public class ListOfferCatalogItemsResponse : MothershipResponse
{
	// Token: 0x06000F89 RID: 3977 RVA: 0x00030841 File Offset: 0x0002EA41
	internal ListOfferCatalogItemsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListOfferCatalogItemsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F8A RID: 3978 RVA: 0x0003085D File Offset: 0x0002EA5D
	internal static HandleRef getCPtr(ListOfferCatalogItemsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F8B RID: 3979 RVA: 0x00030874 File Offset: 0x0002EA74
	internal static HandleRef swigRelease(ListOfferCatalogItemsResponse obj)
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

	// Token: 0x06000F8C RID: 3980 RVA: 0x000308AC File Offset: 0x0002EAAC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListOfferCatalogItemsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000F8D RID: 3981 RVA: 0x0003092C File Offset: 0x0002EB2C
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListOfferCatalogItemsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000F8E RID: 3982 RVA: 0x00030948 File Offset: 0x0002EB48
	public static ListOfferCatalogItemsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListOfferCatalogItemsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListOfferCatalogItemsResponse result = (intPtr == IntPtr.Zero) ? null : new ListOfferCatalogItemsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700022F RID: 559
	// (get) Token: 0x06000F90 RID: 3984 RVA: 0x000309A8 File Offset: 0x0002EBA8
	// (set) Token: 0x06000F8F RID: 3983 RVA: 0x00030985 File Offset: 0x0002EB85
	public OfferCatalogItemVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListOfferCatalogItemsResponse_Results_get(this.swigCPtr);
			OfferCatalogItemVector result = (intPtr == IntPtr.Zero) ? null : new OfferCatalogItemVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListOfferCatalogItemsResponse_Results_set(this.swigCPtr, OfferCatalogItemVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000F91 RID: 3985 RVA: 0x000309E5 File Offset: 0x0002EBE5
	public ListOfferCatalogItemsResponse() : this(MothershipApiPINVOKE.new_ListOfferCatalogItemsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002F6 RID: 758
	private HandleRef swigCPtr;

	// Token: 0x040002F7 RID: 759
	public static readonly string Results_name = MothershipApiPINVOKE.ListOfferCatalogItemsResponse_Results_name_get();
}
