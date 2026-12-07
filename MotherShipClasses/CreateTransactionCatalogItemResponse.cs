using System;
using System.Runtime.InteropServices;

// Token: 0x02000076 RID: 118
public class CreateTransactionCatalogItemResponse : MothershipResponse
{
	// Token: 0x060005DD RID: 1501 RVA: 0x000132D0 File Offset: 0x000114D0
	internal CreateTransactionCatalogItemResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateTransactionCatalogItemResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060005DE RID: 1502 RVA: 0x000132EC File Offset: 0x000114EC
	internal static HandleRef getCPtr(CreateTransactionCatalogItemResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060005DF RID: 1503 RVA: 0x00013303 File Offset: 0x00011503
	internal static HandleRef swigRelease(CreateTransactionCatalogItemResponse obj)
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

	// Token: 0x060005E0 RID: 1504 RVA: 0x0001333C File Offset: 0x0001153C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateTransactionCatalogItemResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060005E1 RID: 1505 RVA: 0x000133BC File Offset: 0x000115BC
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.CreateTransactionCatalogItemResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060005E2 RID: 1506 RVA: 0x000133D8 File Offset: 0x000115D8
	public static CreateTransactionCatalogItemResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.CreateTransactionCatalogItemResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		CreateTransactionCatalogItemResponse result = (intPtr == IntPtr.Zero) ? null : new CreateTransactionCatalogItemResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x060005E4 RID: 1508 RVA: 0x00013438 File Offset: 0x00011638
	// (set) Token: 0x060005E3 RID: 1507 RVA: 0x00013415 File Offset: 0x00011615
	public MothershipTransactionCatalogItem item
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.CreateTransactionCatalogItemResponse_item_get(this.swigCPtr);
			MothershipTransactionCatalogItem result = (intPtr == IntPtr.Zero) ? null : new MothershipTransactionCatalogItem(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTransactionCatalogItemResponse_item_set(this.swigCPtr, MothershipTransactionCatalogItem.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060005E5 RID: 1509 RVA: 0x00013475 File Offset: 0x00011675
	public CreateTransactionCatalogItemResponse() : this(MothershipApiPINVOKE.new_CreateTransactionCatalogItemResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000124 RID: 292
	private HandleRef swigCPtr;
}
