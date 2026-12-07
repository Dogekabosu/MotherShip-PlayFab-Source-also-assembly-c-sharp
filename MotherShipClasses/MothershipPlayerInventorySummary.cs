using System;
using System.Runtime.InteropServices;

// Token: 0x020001AB RID: 427
public class MothershipPlayerInventorySummary : IDisposable
{
	// Token: 0x06003188 RID: 12680 RVA: 0x00041CA9 File Offset: 0x0003FEA9
	internal MothershipPlayerInventorySummary(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003189 RID: 12681 RVA: 0x00041CC5 File Offset: 0x0003FEC5
	internal static HandleRef getCPtr(MothershipPlayerInventorySummary obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600318A RID: 12682 RVA: 0x00041CDC File Offset: 0x0003FEDC
	internal static HandleRef swigRelease(MothershipPlayerInventorySummary obj)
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

	// Token: 0x0600318B RID: 12683 RVA: 0x00041D14 File Offset: 0x0003FF14
	~MothershipPlayerInventorySummary()
	{
		this.Dispose(false);
	}

	// Token: 0x0600318C RID: 12684 RVA: 0x00041D44 File Offset: 0x0003FF44
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600318D RID: 12685 RVA: 0x00041D54 File Offset: 0x0003FF54
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipPlayerInventorySummary(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000360 RID: 864
	// (get) Token: 0x0600318F RID: 12687 RVA: 0x00041DE7 File Offset: 0x0003FFE7
	// (set) Token: 0x0600318E RID: 12686 RVA: 0x00041DCC File Offset: 0x0003FFCC
	public string platform
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPlayerInventorySummary_platform_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerInventorySummary_platform_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000361 RID: 865
	// (get) Token: 0x06003191 RID: 12689 RVA: 0x00041E1C File Offset: 0x0004001C
	// (set) Token: 0x06003190 RID: 12688 RVA: 0x00041E01 File Offset: 0x00040001
	public bool isPrimary
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipPlayerInventorySummary_isPrimary_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerInventorySummary_isPrimary_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000362 RID: 866
	// (get) Token: 0x06003193 RID: 12691 RVA: 0x00041E58 File Offset: 0x00040058
	// (set) Token: 0x06003192 RID: 12690 RVA: 0x00041E36 File Offset: 0x00040036
	public InventoryItemSummaryVector entitlements
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipPlayerInventorySummary_entitlements_get(this.swigCPtr);
			InventoryItemSummaryVector result = (intPtr == IntPtr.Zero) ? null : new InventoryItemSummaryVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerInventorySummary_entitlements_set(this.swigCPtr, InventoryItemSummaryVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003194 RID: 12692 RVA: 0x00041E95 File Offset: 0x00040095
	public bool ParseFromString(string string_)
	{
		bool result = MothershipApiPINVOKE.MothershipPlayerInventorySummary_ParseFromString(this.swigCPtr, string_);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003195 RID: 12693 RVA: 0x00041EB0 File Offset: 0x000400B0
	public MothershipPlayerInventorySummary() : this(MothershipApiPINVOKE.new_MothershipPlayerInventorySummary(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003DB RID: 987
	private HandleRef swigCPtr;

	// Token: 0x040003DC RID: 988
	protected bool swigCMemOwn;
}
