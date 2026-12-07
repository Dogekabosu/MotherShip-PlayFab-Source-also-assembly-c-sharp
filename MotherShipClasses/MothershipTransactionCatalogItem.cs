using System;
using System.Runtime.InteropServices;

// Token: 0x020001C3 RID: 451
public class MothershipTransactionCatalogItem : IDisposable
{
	// Token: 0x06003358 RID: 13144 RVA: 0x0004618F File Offset: 0x0004438F
	internal MothershipTransactionCatalogItem(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003359 RID: 13145 RVA: 0x000461AB File Offset: 0x000443AB
	internal static HandleRef getCPtr(MothershipTransactionCatalogItem obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600335A RID: 13146 RVA: 0x000461C2 File Offset: 0x000443C2
	internal static HandleRef swigRelease(MothershipTransactionCatalogItem obj)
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

	// Token: 0x0600335B RID: 13147 RVA: 0x000461FC File Offset: 0x000443FC
	~MothershipTransactionCatalogItem()
	{
		this.Dispose(false);
	}

	// Token: 0x0600335C RID: 13148 RVA: 0x0004622C File Offset: 0x0004442C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600335D RID: 13149 RVA: 0x0004623C File Offset: 0x0004443C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipTransactionCatalogItem(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600335E RID: 13150 RVA: 0x000462B4 File Offset: 0x000444B4
	public bool ParseFromString(string body)
	{
		bool result = MothershipApiPINVOKE.MothershipTransactionCatalogItem_ParseFromString(this.swigCPtr, body);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170003B7 RID: 951
	// (get) Token: 0x06003360 RID: 13152 RVA: 0x000462EA File Offset: 0x000444EA
	// (set) Token: 0x0600335F RID: 13151 RVA: 0x000462CF File Offset: 0x000444CF
	public string transactionId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTransactionCatalogItem_transactionId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTransactionCatalogItem_transactionId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003B8 RID: 952
	// (get) Token: 0x06003362 RID: 13154 RVA: 0x0004631F File Offset: 0x0004451F
	// (set) Token: 0x06003361 RID: 13153 RVA: 0x00046304 File Offset: 0x00044504
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTransactionCatalogItem_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTransactionCatalogItem_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003B9 RID: 953
	// (get) Token: 0x06003364 RID: 13156 RVA: 0x00046354 File Offset: 0x00044554
	// (set) Token: 0x06003363 RID: 13155 RVA: 0x00046339 File Offset: 0x00044539
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTransactionCatalogItem_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTransactionCatalogItem_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003BA RID: 954
	// (get) Token: 0x06003366 RID: 13158 RVA: 0x00046389 File Offset: 0x00044589
	// (set) Token: 0x06003365 RID: 13157 RVA: 0x0004636E File Offset: 0x0004456E
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTransactionCatalogItem_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTransactionCatalogItem_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003BB RID: 955
	// (get) Token: 0x06003368 RID: 13160 RVA: 0x000463BE File Offset: 0x000445BE
	// (set) Token: 0x06003367 RID: 13159 RVA: 0x000463A3 File Offset: 0x000445A3
	public string externalServiceName
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTransactionCatalogItem_externalServiceName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTransactionCatalogItem_externalServiceName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003BC RID: 956
	// (get) Token: 0x0600336A RID: 13162 RVA: 0x000463F3 File Offset: 0x000445F3
	// (set) Token: 0x06003369 RID: 13161 RVA: 0x000463D8 File Offset: 0x000445D8
	public string externalServiceEntitlementId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTransactionCatalogItem_externalServiceEntitlementId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTransactionCatalogItem_externalServiceEntitlementId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003BD RID: 957
	// (get) Token: 0x0600336C RID: 13164 RVA: 0x00046430 File Offset: 0x00044630
	// (set) Token: 0x0600336B RID: 13163 RVA: 0x0004640D File Offset: 0x0004460D
	public StringIntMap inventoryChanges
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipTransactionCatalogItem_inventoryChanges_get(this.swigCPtr);
			StringIntMap result = (intPtr == IntPtr.Zero) ? null : new StringIntMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTransactionCatalogItem_inventoryChanges_set(this.swigCPtr, StringIntMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003BE RID: 958
	// (get) Token: 0x0600336E RID: 13166 RVA: 0x00046488 File Offset: 0x00044688
	// (set) Token: 0x0600336D RID: 13165 RVA: 0x0004646D File Offset: 0x0004466D
	public bool sunset
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipTransactionCatalogItem_sunset_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTransactionCatalogItem_sunset_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600336F RID: 13167 RVA: 0x000464A2 File Offset: 0x000446A2
	public MothershipTransactionCatalogItem() : this(MothershipApiPINVOKE.new_MothershipTransactionCatalogItem(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000405 RID: 1029
	private HandleRef swigCPtr;

	// Token: 0x04000406 RID: 1030
	protected bool swigCMemOwn;
}
