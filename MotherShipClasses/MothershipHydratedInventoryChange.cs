using System;
using System.Runtime.InteropServices;

// Token: 0x020001A2 RID: 418
public class MothershipHydratedInventoryChange : IDisposable
{
	// Token: 0x060030D2 RID: 12498 RVA: 0x00040298 File Offset: 0x0003E498
	internal MothershipHydratedInventoryChange(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060030D3 RID: 12499 RVA: 0x000402B4 File Offset: 0x0003E4B4
	internal static HandleRef getCPtr(MothershipHydratedInventoryChange obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060030D4 RID: 12500 RVA: 0x000402CB File Offset: 0x0003E4CB
	internal static HandleRef swigRelease(MothershipHydratedInventoryChange obj)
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

	// Token: 0x060030D5 RID: 12501 RVA: 0x00040304 File Offset: 0x0003E504
	~MothershipHydratedInventoryChange()
	{
		this.Dispose(false);
	}

	// Token: 0x060030D6 RID: 12502 RVA: 0x00040334 File Offset: 0x0003E534
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060030D7 RID: 12503 RVA: 0x00040344 File Offset: 0x0003E544
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipHydratedInventoryChange(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x060030D8 RID: 12504 RVA: 0x000403BC File Offset: 0x0003E5BC
	public bool ParseFromString(string body)
	{
		bool result = MothershipApiPINVOKE.MothershipHydratedInventoryChange_ParseFromString(this.swigCPtr, body);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060030D9 RID: 12505 RVA: 0x000403D7 File Offset: 0x0003E5D7
	public bool ToJson(SWIGTYPE_p_rapidjson__Value inventoryChange, SWIGTYPE_p_rapidjson__Document body)
	{
		bool result = MothershipApiPINVOKE.MothershipHydratedInventoryChange_ToJson(this.swigCPtr, SWIGTYPE_p_rapidjson__Value.getCPtr(inventoryChange), SWIGTYPE_p_rapidjson__Document.getCPtr(body));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000327 RID: 807
	// (get) Token: 0x060030DB RID: 12507 RVA: 0x00040420 File Offset: 0x0003E620
	// (set) Token: 0x060030DA RID: 12506 RVA: 0x000403FD File Offset: 0x0003E5FD
	public MothershipEntitlementCatalogItem Entitlement
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipHydratedInventoryChange_Entitlement_get(this.swigCPtr);
			MothershipEntitlementCatalogItem result = (intPtr == IntPtr.Zero) ? null : new MothershipEntitlementCatalogItem(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHydratedInventoryChange_Entitlement_set(this.swigCPtr, MothershipEntitlementCatalogItem.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000328 RID: 808
	// (get) Token: 0x060030DD RID: 12509 RVA: 0x00040478 File Offset: 0x0003E678
	// (set) Token: 0x060030DC RID: 12508 RVA: 0x0004045D File Offset: 0x0003E65D
	public int Delta
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipHydratedInventoryChange_Delta_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHydratedInventoryChange_Delta_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060030DE RID: 12510 RVA: 0x00040492 File Offset: 0x0003E692
	public MothershipHydratedInventoryChange() : this(MothershipApiPINVOKE.new_MothershipHydratedInventoryChange(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003B7 RID: 951
	private HandleRef swigCPtr;

	// Token: 0x040003B8 RID: 952
	protected bool swigCMemOwn;
}
