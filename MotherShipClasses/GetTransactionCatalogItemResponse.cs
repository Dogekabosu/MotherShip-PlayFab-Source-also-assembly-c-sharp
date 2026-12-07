using System;
using System.Runtime.InteropServices;

// Token: 0x020000F7 RID: 247
public class GetTransactionCatalogItemResponse : MothershipResponse
{
	// Token: 0x06000B0D RID: 2829 RVA: 0x00023AB2 File Offset: 0x00021CB2
	internal GetTransactionCatalogItemResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetTransactionCatalogItemResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B0E RID: 2830 RVA: 0x00023ACE File Offset: 0x00021CCE
	internal static HandleRef getCPtr(GetTransactionCatalogItemResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B0F RID: 2831 RVA: 0x00023AE5 File Offset: 0x00021CE5
	internal static HandleRef swigRelease(GetTransactionCatalogItemResponse obj)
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

	// Token: 0x06000B10 RID: 2832 RVA: 0x00023B1C File Offset: 0x00021D1C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetTransactionCatalogItemResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000B11 RID: 2833 RVA: 0x00023B9C File Offset: 0x00021D9C
	public override bool ParseFromResponseString(string response)
	{
		bool transactionCatalogItemResponse_ParseFromResponseString = MothershipApiPINVOKE.GetTransactionCatalogItemResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return transactionCatalogItemResponse_ParseFromResponseString;
	}

	// Token: 0x06000B12 RID: 2834 RVA: 0x00023BB8 File Offset: 0x00021DB8
	public static GetTransactionCatalogItemResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr transactionCatalogItemResponse_FromMothershipResponse = MothershipApiPINVOKE.GetTransactionCatalogItemResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetTransactionCatalogItemResponse result = (transactionCatalogItemResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetTransactionCatalogItemResponse(transactionCatalogItemResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x06000B14 RID: 2836 RVA: 0x00023C18 File Offset: 0x00021E18
	// (set) Token: 0x06000B13 RID: 2835 RVA: 0x00023BF5 File Offset: 0x00021DF5
	public MothershipTransactionCatalogItem item
	{
		get
		{
			IntPtr transactionCatalogItemResponse_item_get = MothershipApiPINVOKE.GetTransactionCatalogItemResponse_item_get(this.swigCPtr);
			MothershipTransactionCatalogItem result = (transactionCatalogItemResponse_item_get == IntPtr.Zero) ? null : new MothershipTransactionCatalogItem(transactionCatalogItemResponse_item_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetTransactionCatalogItemResponse_item_set(this.swigCPtr, MothershipTransactionCatalogItem.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000B15 RID: 2837 RVA: 0x00023C55 File Offset: 0x00021E55
	public GetTransactionCatalogItemResponse() : this(MothershipApiPINVOKE.new_GetTransactionCatalogItemResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000249 RID: 585
	private HandleRef swigCPtr;
}
