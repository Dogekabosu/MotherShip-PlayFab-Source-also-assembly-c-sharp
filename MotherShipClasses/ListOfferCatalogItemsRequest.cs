using System;
using System.Runtime.InteropServices;

// Token: 0x02000146 RID: 326
public class ListOfferCatalogItemsRequest : MothershipRequest
{
	// Token: 0x06000F7F RID: 3967 RVA: 0x000306B0 File Offset: 0x0002E8B0
	internal ListOfferCatalogItemsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListOfferCatalogItemsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F80 RID: 3968 RVA: 0x000306CC File Offset: 0x0002E8CC
	internal static HandleRef getCPtr(ListOfferCatalogItemsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F81 RID: 3969 RVA: 0x000306E3 File Offset: 0x0002E8E3
	internal static HandleRef swigRelease(ListOfferCatalogItemsRequest obj)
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

	// Token: 0x06000F82 RID: 3970 RVA: 0x0003071C File Offset: 0x0002E91C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListOfferCatalogItemsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000F83 RID: 3971 RVA: 0x0003079C File Offset: 0x0002E99C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListOfferCatalogItemsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700022D RID: 557
	// (get) Token: 0x06000F85 RID: 3973 RVA: 0x000307D7 File Offset: 0x0002E9D7
	// (set) Token: 0x06000F84 RID: 3972 RVA: 0x000307BC File Offset: 0x0002E9BC
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListOfferCatalogItemsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListOfferCatalogItemsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700022E RID: 558
	// (get) Token: 0x06000F87 RID: 3975 RVA: 0x0003080C File Offset: 0x0002EA0C
	// (set) Token: 0x06000F86 RID: 3974 RVA: 0x000307F1 File Offset: 0x0002E9F1
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListOfferCatalogItemsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListOfferCatalogItemsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000F88 RID: 3976 RVA: 0x00030826 File Offset: 0x0002EA26
	public ListOfferCatalogItemsRequest() : this(MothershipApiPINVOKE.new_ListOfferCatalogItemsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002F5 RID: 757
	private HandleRef swigCPtr;
}
