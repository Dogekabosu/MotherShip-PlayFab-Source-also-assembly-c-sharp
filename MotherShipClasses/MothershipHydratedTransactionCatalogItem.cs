using System;
using System.Runtime.InteropServices;

// Token: 0x020001A3 RID: 419
public class MothershipHydratedTransactionCatalogItem : IDisposable
{
	// Token: 0x060030DF RID: 12511 RVA: 0x000404AD File Offset: 0x0003E6AD
	internal MothershipHydratedTransactionCatalogItem(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060030E0 RID: 12512 RVA: 0x000404C9 File Offset: 0x0003E6C9
	internal static HandleRef getCPtr(MothershipHydratedTransactionCatalogItem obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060030E1 RID: 12513 RVA: 0x000404E0 File Offset: 0x0003E6E0
	internal static HandleRef swigRelease(MothershipHydratedTransactionCatalogItem obj)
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

	// Token: 0x060030E2 RID: 12514 RVA: 0x00040518 File Offset: 0x0003E718
	~MothershipHydratedTransactionCatalogItem()
	{
		this.Dispose(false);
	}

	// Token: 0x060030E3 RID: 12515 RVA: 0x00040548 File Offset: 0x0003E748
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060030E4 RID: 12516 RVA: 0x00040558 File Offset: 0x0003E758
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipHydratedTransactionCatalogItem(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x060030E5 RID: 12517 RVA: 0x000405D0 File Offset: 0x0003E7D0
	public bool ParseFromString(string body)
	{
		bool result = MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_ParseFromString(this.swigCPtr, body);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000329 RID: 809
	// (get) Token: 0x060030E7 RID: 12519 RVA: 0x00040606 File Offset: 0x0003E806
	// (set) Token: 0x060030E6 RID: 12518 RVA: 0x000405EB File Offset: 0x0003E7EB
	public string transactionId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_transactionId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_transactionId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700032A RID: 810
	// (get) Token: 0x060030E9 RID: 12521 RVA: 0x0004063B File Offset: 0x0003E83B
	// (set) Token: 0x060030E8 RID: 12520 RVA: 0x00040620 File Offset: 0x0003E820
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700032B RID: 811
	// (get) Token: 0x060030EB RID: 12523 RVA: 0x00040670 File Offset: 0x0003E870
	// (set) Token: 0x060030EA RID: 12522 RVA: 0x00040655 File Offset: 0x0003E855
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700032C RID: 812
	// (get) Token: 0x060030ED RID: 12525 RVA: 0x000406A5 File Offset: 0x0003E8A5
	// (set) Token: 0x060030EC RID: 12524 RVA: 0x0004068A File Offset: 0x0003E88A
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700032D RID: 813
	// (get) Token: 0x060030EF RID: 12527 RVA: 0x000406E0 File Offset: 0x0003E8E0
	// (set) Token: 0x060030EE RID: 12526 RVA: 0x000406BF File Offset: 0x0003E8BF
	public HydratedInventoryChangeMap inventoryChanges
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_inventoryChanges_get(this.swigCPtr);
			HydratedInventoryChangeMap result = (intPtr == IntPtr.Zero) ? null : new HydratedInventoryChangeMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_inventoryChanges_set(this.swigCPtr, HydratedInventoryChangeMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700032E RID: 814
	// (get) Token: 0x060030F1 RID: 12529 RVA: 0x00040738 File Offset: 0x0003E938
	// (set) Token: 0x060030F0 RID: 12528 RVA: 0x0004071D File Offset: 0x0003E91D
	public string display_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_display_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_display_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700032F RID: 815
	// (get) Token: 0x060030F3 RID: 12531 RVA: 0x0004076D File Offset: 0x0003E96D
	// (set) Token: 0x060030F2 RID: 12530 RVA: 0x00040752 File Offset: 0x0003E952
	public string display_description
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_display_description_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_display_description_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060030F4 RID: 12532 RVA: 0x00040787 File Offset: 0x0003E987
	public bool isEmpty()
	{
		bool result = MothershipApiPINVOKE.MothershipHydratedTransactionCatalogItem_isEmpty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060030F5 RID: 12533 RVA: 0x000407A1 File Offset: 0x0003E9A1
	public MothershipHydratedTransactionCatalogItem() : this(MothershipApiPINVOKE.new_MothershipHydratedTransactionCatalogItem(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003B9 RID: 953
	private HandleRef swigCPtr;

	// Token: 0x040003BA RID: 954
	protected bool swigCMemOwn;
}
