using System;
using System.Runtime.InteropServices;

// Token: 0x020002B5 RID: 693
public class UpdateTransactionCatalogItemResponse : MothershipResponse
{
	// Token: 0x06004200 RID: 16896 RVA: 0x0006D25D File Offset: 0x0006B45D
	internal UpdateTransactionCatalogItemResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateTransactionCatalogItemResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004201 RID: 16897 RVA: 0x0006D279 File Offset: 0x0006B479
	internal static HandleRef getCPtr(UpdateTransactionCatalogItemResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004202 RID: 16898 RVA: 0x0006D290 File Offset: 0x0006B490
	internal static HandleRef swigRelease(UpdateTransactionCatalogItemResponse obj)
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

	// Token: 0x06004203 RID: 16899 RVA: 0x0006D2C8 File Offset: 0x0006B4C8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateTransactionCatalogItemResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004204 RID: 16900 RVA: 0x0006D348 File Offset: 0x0006B548
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UpdateTransactionCatalogItemResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004205 RID: 16901 RVA: 0x0006D364 File Offset: 0x0006B564
	public static UpdateTransactionCatalogItemResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UpdateTransactionCatalogItemResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UpdateTransactionCatalogItemResponse result = (intPtr == IntPtr.Zero) ? null : new UpdateTransactionCatalogItemResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000625 RID: 1573
	// (get) Token: 0x06004207 RID: 16903 RVA: 0x0006D3C4 File Offset: 0x0006B5C4
	// (set) Token: 0x06004206 RID: 16902 RVA: 0x0006D3A1 File Offset: 0x0006B5A1
	public MothershipTransactionCatalogItem item
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateTransactionCatalogItemResponse_item_get(this.swigCPtr);
			MothershipTransactionCatalogItem result = (intPtr == IntPtr.Zero) ? null : new MothershipTransactionCatalogItem(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTransactionCatalogItemResponse_item_set(this.swigCPtr, MothershipTransactionCatalogItem.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004208 RID: 16904 RVA: 0x0006D401 File Offset: 0x0006B601
	public UpdateTransactionCatalogItemResponse() : this(MothershipApiPINVOKE.new_UpdateTransactionCatalogItemResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005FB RID: 1531
	private HandleRef swigCPtr;
}
