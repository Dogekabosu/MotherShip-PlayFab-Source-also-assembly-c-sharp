using System;
using System.Runtime.InteropServices;

// Token: 0x02000192 RID: 402
public class MothershipEntitlementCatalogItem : IDisposable
{
	// Token: 0x06002FF8 RID: 12280 RVA: 0x0003E220 File Offset: 0x0003C420
	internal MothershipEntitlementCatalogItem(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06002FF9 RID: 12281 RVA: 0x0003E23C File Offset: 0x0003C43C
	internal static HandleRef getCPtr(MothershipEntitlementCatalogItem obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06002FFA RID: 12282 RVA: 0x0003E253 File Offset: 0x0003C453
	internal static HandleRef swigRelease(MothershipEntitlementCatalogItem obj)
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

	// Token: 0x06002FFB RID: 12283 RVA: 0x0003E28C File Offset: 0x0003C48C
	~MothershipEntitlementCatalogItem()
	{
		this.Dispose(false);
	}

	// Token: 0x06002FFC RID: 12284 RVA: 0x0003E2BC File Offset: 0x0003C4BC
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06002FFD RID: 12285 RVA: 0x0003E2CC File Offset: 0x0003C4CC
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipEntitlementCatalogItem(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06002FFE RID: 12286 RVA: 0x0003E344 File Offset: 0x0003C544
	public bool ParseFromString(string body)
	{
		bool result = MothershipApiPINVOKE.MothershipEntitlementCatalogItem_ParseFromString(this.swigCPtr, body);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FFF RID: 12287 RVA: 0x0003E35F File Offset: 0x0003C55F
	public bool ToJson(SWIGTYPE_p_rapidjson__Value catalogItem, SWIGTYPE_p_rapidjson__Document body)
	{
		bool result = MothershipApiPINVOKE.MothershipEntitlementCatalogItem_ToJson(this.swigCPtr, SWIGTYPE_p_rapidjson__Value.getCPtr(catalogItem), SWIGTYPE_p_rapidjson__Document.getCPtr(body));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170002F1 RID: 753
	// (get) Token: 0x06003001 RID: 12289 RVA: 0x0003E3A0 File Offset: 0x0003C5A0
	// (set) Token: 0x06003000 RID: 12288 RVA: 0x0003E385 File Offset: 0x0003C585
	public string entitlementId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementCatalogItem_entitlementId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementCatalogItem_entitlementId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002F2 RID: 754
	// (get) Token: 0x06003003 RID: 12291 RVA: 0x0003E3D5 File Offset: 0x0003C5D5
	// (set) Token: 0x06003002 RID: 12290 RVA: 0x0003E3BA File Offset: 0x0003C5BA
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementCatalogItem_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementCatalogItem_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002F3 RID: 755
	// (get) Token: 0x06003005 RID: 12293 RVA: 0x0003E40A File Offset: 0x0003C60A
	// (set) Token: 0x06003004 RID: 12292 RVA: 0x0003E3EF File Offset: 0x0003C5EF
	public string inGameId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementCatalogItem_inGameId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementCatalogItem_inGameId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002F4 RID: 756
	// (get) Token: 0x06003007 RID: 12295 RVA: 0x0003E43F File Offset: 0x0003C63F
	// (set) Token: 0x06003006 RID: 12294 RVA: 0x0003E424 File Offset: 0x0003C624
	public string type
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementCatalogItem_type_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementCatalogItem_type_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002F5 RID: 757
	// (get) Token: 0x06003009 RID: 12297 RVA: 0x0003E474 File Offset: 0x0003C674
	// (set) Token: 0x06003008 RID: 12296 RVA: 0x0003E459 File Offset: 0x0003C659
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementCatalogItem_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementCatalogItem_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002F6 RID: 758
	// (get) Token: 0x0600300B RID: 12299 RVA: 0x0003E4A9 File Offset: 0x0003C6A9
	// (set) Token: 0x0600300A RID: 12298 RVA: 0x0003E48E File Offset: 0x0003C68E
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementCatalogItem_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementCatalogItem_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002F7 RID: 759
	// (get) Token: 0x0600300D RID: 12301 RVA: 0x0003E4DE File Offset: 0x0003C6DE
	// (set) Token: 0x0600300C RID: 12300 RVA: 0x0003E4C3 File Offset: 0x0003C6C3
	public string display_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementCatalogItem_display_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementCatalogItem_display_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002F8 RID: 760
	// (get) Token: 0x0600300F RID: 12303 RVA: 0x0003E513 File Offset: 0x0003C713
	// (set) Token: 0x0600300E RID: 12302 RVA: 0x0003E4F8 File Offset: 0x0003C6F8
	public string display_description
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementCatalogItem_display_description_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementCatalogItem_display_description_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003010 RID: 12304 RVA: 0x0003E52D File Offset: 0x0003C72D
	public MothershipEntitlementCatalogItem() : this(MothershipApiPINVOKE.new_MothershipEntitlementCatalogItem(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400039B RID: 923
	private HandleRef swigCPtr;

	// Token: 0x0400039C RID: 924
	protected bool swigCMemOwn;
}
