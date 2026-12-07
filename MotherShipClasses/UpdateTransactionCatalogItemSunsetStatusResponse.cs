using System;
using System.Runtime.InteropServices;

// Token: 0x020002B9 RID: 697
public class UpdateTransactionCatalogItemSunsetStatusResponse : MothershipResponse
{
	// Token: 0x06004227 RID: 16935 RVA: 0x0006D9E3 File Offset: 0x0006BBE3
	internal UpdateTransactionCatalogItemSunsetStatusResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004228 RID: 16936 RVA: 0x0006D9FF File Offset: 0x0006BBFF
	internal static HandleRef getCPtr(UpdateTransactionCatalogItemSunsetStatusResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004229 RID: 16937 RVA: 0x0006DA16 File Offset: 0x0006BC16
	internal static HandleRef swigRelease(UpdateTransactionCatalogItemSunsetStatusResponse obj)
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

	// Token: 0x0600422A RID: 16938 RVA: 0x0006DA50 File Offset: 0x0006BC50
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateTransactionCatalogItemSunsetStatusResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600422B RID: 16939 RVA: 0x0006DAD0 File Offset: 0x0006BCD0
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600422C RID: 16940 RVA: 0x0006DAEC File Offset: 0x0006BCEC
	public static UpdateTransactionCatalogItemSunsetStatusResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UpdateTransactionCatalogItemSunsetStatusResponse result = (intPtr == IntPtr.Zero) ? null : new UpdateTransactionCatalogItemSunsetStatusResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700062A RID: 1578
	// (get) Token: 0x0600422E RID: 16942 RVA: 0x0006DB4C File Offset: 0x0006BD4C
	// (set) Token: 0x0600422D RID: 16941 RVA: 0x0006DB29 File Offset: 0x0006BD29
	public MothershipTransactionCatalogItem item
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusResponse_item_get(this.swigCPtr);
			MothershipTransactionCatalogItem result = (intPtr == IntPtr.Zero) ? null : new MothershipTransactionCatalogItem(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusResponse_item_set(this.swigCPtr, MothershipTransactionCatalogItem.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600422F RID: 16943 RVA: 0x0006DB89 File Offset: 0x0006BD89
	public UpdateTransactionCatalogItemSunsetStatusResponse() : this(MothershipApiPINVOKE.new_UpdateTransactionCatalogItemSunsetStatusResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000602 RID: 1538
	private HandleRef swigCPtr;
}
