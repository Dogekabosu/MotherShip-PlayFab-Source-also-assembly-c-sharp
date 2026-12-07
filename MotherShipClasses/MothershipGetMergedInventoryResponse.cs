using System;
using System.Runtime.InteropServices;

// Token: 0x0200019B RID: 411
public class MothershipGetMergedInventoryResponse : MothershipResponse
{
	// Token: 0x06003089 RID: 12425 RVA: 0x0003F68A File Offset: 0x0003D88A
	internal MothershipGetMergedInventoryResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipGetMergedInventoryResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600308A RID: 12426 RVA: 0x0003F6A6 File Offset: 0x0003D8A6
	internal static HandleRef getCPtr(MothershipGetMergedInventoryResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600308B RID: 12427 RVA: 0x0003F6BD File Offset: 0x0003D8BD
	internal static HandleRef swigRelease(MothershipGetMergedInventoryResponse obj)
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

	// Token: 0x0600308C RID: 12428 RVA: 0x0003F6F4 File Offset: 0x0003D8F4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipGetMergedInventoryResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000317 RID: 791
	// (get) Token: 0x0600308E RID: 12430 RVA: 0x0003F794 File Offset: 0x0003D994
	// (set) Token: 0x0600308D RID: 12429 RVA: 0x0003F774 File Offset: 0x0003D974
	public InventoryItemSummaryVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipGetMergedInventoryResponse_Results_get(this.swigCPtr);
			InventoryItemSummaryVector result = (intPtr == IntPtr.Zero) ? null : new InventoryItemSummaryVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetMergedInventoryResponse_Results_set(this.swigCPtr, InventoryItemSummaryVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600308F RID: 12431 RVA: 0x0003F7D1 File Offset: 0x0003D9D1
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipGetMergedInventoryResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003090 RID: 12432 RVA: 0x0003F7EC File Offset: 0x0003D9EC
	public static MothershipGetMergedInventoryResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.MothershipGetMergedInventoryResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		MothershipGetMergedInventoryResponse result = (intPtr == IntPtr.Zero) ? null : new MothershipGetMergedInventoryResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003091 RID: 12433 RVA: 0x0003F829 File Offset: 0x0003DA29
	public MothershipGetMergedInventoryResponse() : this(MothershipApiPINVOKE.new_MothershipGetMergedInventoryResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003A8 RID: 936
	private HandleRef swigCPtr;
}
