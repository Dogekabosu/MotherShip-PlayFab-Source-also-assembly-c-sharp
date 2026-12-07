using System;
using System.Runtime.InteropServices;

// Token: 0x02000075 RID: 117
public class CreateTransactionCatalogItemRequest : MothershipRequest
{
	// Token: 0x060005CB RID: 1483 RVA: 0x0001303F File Offset: 0x0001123F
	internal CreateTransactionCatalogItemRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateTransactionCatalogItemRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060005CC RID: 1484 RVA: 0x0001305B File Offset: 0x0001125B
	internal static HandleRef getCPtr(CreateTransactionCatalogItemRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060005CD RID: 1485 RVA: 0x00013072 File Offset: 0x00011272
	internal static HandleRef swigRelease(CreateTransactionCatalogItemRequest obj)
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

	// Token: 0x060005CE RID: 1486 RVA: 0x000130AC File Offset: 0x000112AC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateTransactionCatalogItemRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060005CF RID: 1487 RVA: 0x0001312C File Offset: 0x0001132C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateTransactionCatalogItemRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x060005D1 RID: 1489 RVA: 0x00013167 File Offset: 0x00011367
	// (set) Token: 0x060005D0 RID: 1488 RVA: 0x0001314C File Offset: 0x0001134C
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTransactionCatalogItemRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTransactionCatalogItemRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x060005D3 RID: 1491 RVA: 0x000131A4 File Offset: 0x000113A4
	// (set) Token: 0x060005D2 RID: 1490 RVA: 0x00013181 File Offset: 0x00011381
	public StringIntMap inventoryChanges
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.CreateTransactionCatalogItemRequest_inventoryChanges_get(this.swigCPtr);
			StringIntMap result = (intPtr == IntPtr.Zero) ? null : new StringIntMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTransactionCatalogItemRequest_inventoryChanges_set(this.swigCPtr, StringIntMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x060005D5 RID: 1493 RVA: 0x000131FC File Offset: 0x000113FC
	// (set) Token: 0x060005D4 RID: 1492 RVA: 0x000131E1 File Offset: 0x000113E1
	public string externalServiceName
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTransactionCatalogItemRequest_externalServiceName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTransactionCatalogItemRequest_externalServiceName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x060005D7 RID: 1495 RVA: 0x00013231 File Offset: 0x00011431
	// (set) Token: 0x060005D6 RID: 1494 RVA: 0x00013216 File Offset: 0x00011416
	public string externalServiceEntitlementId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTransactionCatalogItemRequest_externalServiceEntitlementId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTransactionCatalogItemRequest_externalServiceEntitlementId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x060005D9 RID: 1497 RVA: 0x00013266 File Offset: 0x00011466
	// (set) Token: 0x060005D8 RID: 1496 RVA: 0x0001324B File Offset: 0x0001144B
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTransactionCatalogItemRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTransactionCatalogItemRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x060005DB RID: 1499 RVA: 0x0001329B File Offset: 0x0001149B
	// (set) Token: 0x060005DA RID: 1498 RVA: 0x00013280 File Offset: 0x00011480
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTransactionCatalogItemRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTransactionCatalogItemRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060005DC RID: 1500 RVA: 0x000132B5 File Offset: 0x000114B5
	public CreateTransactionCatalogItemRequest() : this(MothershipApiPINVOKE.new_CreateTransactionCatalogItemRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000123 RID: 291
	private HandleRef swigCPtr;
}
