using System;
using System.Runtime.InteropServices;

// Token: 0x0200027F RID: 639
public class UpdateEntitlementCatalogItemRequest : MothershipRequest
{
	// Token: 0x06003FA6 RID: 16294 RVA: 0x0006600B File Offset: 0x0006420B
	internal UpdateEntitlementCatalogItemRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateEntitlementCatalogItemRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003FA7 RID: 16295 RVA: 0x00066027 File Offset: 0x00064227
	internal static HandleRef getCPtr(UpdateEntitlementCatalogItemRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003FA8 RID: 16296 RVA: 0x0006603E File Offset: 0x0006423E
	internal static HandleRef swigRelease(UpdateEntitlementCatalogItemRequest obj)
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

	// Token: 0x06003FA9 RID: 16297 RVA: 0x00066078 File Offset: 0x00064278
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateEntitlementCatalogItemRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003FAA RID: 16298 RVA: 0x000660F8 File Offset: 0x000642F8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateEntitlementCatalogItemRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005BE RID: 1470
	// (get) Token: 0x06003FAC RID: 16300 RVA: 0x00066133 File Offset: 0x00064333
	// (set) Token: 0x06003FAB RID: 16299 RVA: 0x00066118 File Offset: 0x00064318
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateEntitlementCatalogItemRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateEntitlementCatalogItemRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005BF RID: 1471
	// (get) Token: 0x06003FAE RID: 16302 RVA: 0x00066168 File Offset: 0x00064368
	// (set) Token: 0x06003FAD RID: 16301 RVA: 0x0006614D File Offset: 0x0006434D
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateEntitlementCatalogItemRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateEntitlementCatalogItemRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005C0 RID: 1472
	// (get) Token: 0x06003FB0 RID: 16304 RVA: 0x0006619D File Offset: 0x0006439D
	// (set) Token: 0x06003FAF RID: 16303 RVA: 0x00066182 File Offset: 0x00064382
	public string entitlementId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateEntitlementCatalogItemRequest_entitlementId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateEntitlementCatalogItemRequest_entitlementId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005C1 RID: 1473
	// (get) Token: 0x06003FB2 RID: 16306 RVA: 0x000661D2 File Offset: 0x000643D2
	// (set) Token: 0x06003FB1 RID: 16305 RVA: 0x000661B7 File Offset: 0x000643B7
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateEntitlementCatalogItemRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateEntitlementCatalogItemRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005C2 RID: 1474
	// (get) Token: 0x06003FB4 RID: 16308 RVA: 0x00066207 File Offset: 0x00064407
	// (set) Token: 0x06003FB3 RID: 16307 RVA: 0x000661EC File Offset: 0x000643EC
	public string inGameId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateEntitlementCatalogItemRequest_inGameId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateEntitlementCatalogItemRequest_inGameId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005C3 RID: 1475
	// (get) Token: 0x06003FB6 RID: 16310 RVA: 0x0006623C File Offset: 0x0006443C
	// (set) Token: 0x06003FB5 RID: 16309 RVA: 0x00066221 File Offset: 0x00064421
	public string type
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateEntitlementCatalogItemRequest_type_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateEntitlementCatalogItemRequest_type_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003FB7 RID: 16311 RVA: 0x00066256 File Offset: 0x00064456
	public UpdateEntitlementCatalogItemRequest() : this(MothershipApiPINVOKE.new_UpdateEntitlementCatalogItemRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400058F RID: 1423
	private HandleRef swigCPtr;
}
