using System;
using System.Runtime.InteropServices;

// Token: 0x0200012B RID: 299
public class ListEntitlementCatalogItemsRequest : MothershipRequest
{
	// Token: 0x06000E10 RID: 3600 RVA: 0x0002C35B File Offset: 0x0002A55B
	internal ListEntitlementCatalogItemsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListEntitlementCatalogItemsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000E11 RID: 3601 RVA: 0x0002C377 File Offset: 0x0002A577
	internal static HandleRef getCPtr(ListEntitlementCatalogItemsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000E12 RID: 3602 RVA: 0x0002C38E File Offset: 0x0002A58E
	internal static HandleRef swigRelease(ListEntitlementCatalogItemsRequest obj)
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

	// Token: 0x06000E13 RID: 3603 RVA: 0x0002C3C8 File Offset: 0x0002A5C8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListEntitlementCatalogItemsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000E14 RID: 3604 RVA: 0x0002C448 File Offset: 0x0002A648
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListEntitlementCatalogItemsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170001F7 RID: 503
	// (get) Token: 0x06000E16 RID: 3606 RVA: 0x0002C483 File Offset: 0x0002A683
	// (set) Token: 0x06000E15 RID: 3605 RVA: 0x0002C468 File Offset: 0x0002A668
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListEntitlementCatalogItemsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListEntitlementCatalogItemsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001F8 RID: 504
	// (get) Token: 0x06000E18 RID: 3608 RVA: 0x0002C4B8 File Offset: 0x0002A6B8
	// (set) Token: 0x06000E17 RID: 3607 RVA: 0x0002C49D File Offset: 0x0002A69D
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListEntitlementCatalogItemsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListEntitlementCatalogItemsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000E19 RID: 3609 RVA: 0x0002C4D2 File Offset: 0x0002A6D2
	public ListEntitlementCatalogItemsRequest() : this(MothershipApiPINVOKE.new_ListEntitlementCatalogItemsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002BC RID: 700
	private HandleRef swigCPtr;
}
