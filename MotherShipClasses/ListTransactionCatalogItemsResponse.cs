using System;
using System.Runtime.InteropServices;

// Token: 0x02000160 RID: 352
public class ListTransactionCatalogItemsResponse : MothershipResponse
{
	// Token: 0x060010A1 RID: 4257 RVA: 0x00033E79 File Offset: 0x00032079
	internal ListTransactionCatalogItemsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListTransactionCatalogItemsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060010A2 RID: 4258 RVA: 0x00033E95 File Offset: 0x00032095
	internal static HandleRef getCPtr(ListTransactionCatalogItemsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060010A3 RID: 4259 RVA: 0x00033EAC File Offset: 0x000320AC
	internal static HandleRef swigRelease(ListTransactionCatalogItemsResponse obj)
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

	// Token: 0x060010A4 RID: 4260 RVA: 0x00033EE4 File Offset: 0x000320E4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListTransactionCatalogItemsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060010A5 RID: 4261 RVA: 0x00033F64 File Offset: 0x00032164
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListTransactionCatalogItemsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060010A6 RID: 4262 RVA: 0x00033F80 File Offset: 0x00032180
	public static ListTransactionCatalogItemsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListTransactionCatalogItemsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListTransactionCatalogItemsResponse result = (intPtr == IntPtr.Zero) ? null : new ListTransactionCatalogItemsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700024F RID: 591
	// (get) Token: 0x060010A8 RID: 4264 RVA: 0x00033FE0 File Offset: 0x000321E0
	// (set) Token: 0x060010A7 RID: 4263 RVA: 0x00033FBD File Offset: 0x000321BD
	public ListTransactionsResultsVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListTransactionCatalogItemsResponse_Results_get(this.swigCPtr);
			ListTransactionsResultsVector result = (intPtr == IntPtr.Zero) ? null : new ListTransactionsResultsVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListTransactionCatalogItemsResponse_Results_set(this.swigCPtr, ListTransactionsResultsVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060010A9 RID: 4265 RVA: 0x0003401D File Offset: 0x0003221D
	public ListTransactionCatalogItemsResponse() : this(MothershipApiPINVOKE.new_ListTransactionCatalogItemsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400032C RID: 812
	private HandleRef swigCPtr;
}
