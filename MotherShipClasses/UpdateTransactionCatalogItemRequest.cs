using System;
using System.Runtime.InteropServices;

// Token: 0x020002B4 RID: 692
public class UpdateTransactionCatalogItemRequest : MothershipRequest
{
	// Token: 0x060041EC RID: 16876 RVA: 0x0006CF97 File Offset: 0x0006B197
	internal UpdateTransactionCatalogItemRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060041ED RID: 16877 RVA: 0x0006CFB3 File Offset: 0x0006B1B3
	internal static HandleRef getCPtr(UpdateTransactionCatalogItemRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060041EE RID: 16878 RVA: 0x0006CFCA File Offset: 0x0006B1CA
	internal static HandleRef swigRelease(UpdateTransactionCatalogItemRequest obj)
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

	// Token: 0x060041EF RID: 16879 RVA: 0x0006D004 File Offset: 0x0006B204
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateTransactionCatalogItemRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060041F0 RID: 16880 RVA: 0x0006D084 File Offset: 0x0006B284
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700061E RID: 1566
	// (get) Token: 0x060041F2 RID: 16882 RVA: 0x0006D0BF File Offset: 0x0006B2BF
	// (set) Token: 0x060041F1 RID: 16881 RVA: 0x0006D0A4 File Offset: 0x0006B2A4
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700061F RID: 1567
	// (get) Token: 0x060041F4 RID: 16884 RVA: 0x0006D0FC File Offset: 0x0006B2FC
	// (set) Token: 0x060041F3 RID: 16883 RVA: 0x0006D0D9 File Offset: 0x0006B2D9
	public StringIntMap inventoryChanges
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_inventoryChanges_get(this.swigCPtr);
			StringIntMap result = (intPtr == IntPtr.Zero) ? null : new StringIntMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_inventoryChanges_set(this.swigCPtr, StringIntMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000620 RID: 1568
	// (get) Token: 0x060041F6 RID: 16886 RVA: 0x0006D154 File Offset: 0x0006B354
	// (set) Token: 0x060041F5 RID: 16885 RVA: 0x0006D139 File Offset: 0x0006B339
	public string externalServiceName
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_externalServiceName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_externalServiceName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000621 RID: 1569
	// (get) Token: 0x060041F8 RID: 16888 RVA: 0x0006D189 File Offset: 0x0006B389
	// (set) Token: 0x060041F7 RID: 16887 RVA: 0x0006D16E File Offset: 0x0006B36E
	public string externalServiceEntitlementId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_externalServiceEntitlementId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_externalServiceEntitlementId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000622 RID: 1570
	// (get) Token: 0x060041FA RID: 16890 RVA: 0x0006D1BE File Offset: 0x0006B3BE
	// (set) Token: 0x060041F9 RID: 16889 RVA: 0x0006D1A3 File Offset: 0x0006B3A3
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000623 RID: 1571
	// (get) Token: 0x060041FC RID: 16892 RVA: 0x0006D1F3 File Offset: 0x0006B3F3
	// (set) Token: 0x060041FB RID: 16891 RVA: 0x0006D1D8 File Offset: 0x0006B3D8
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000624 RID: 1572
	// (get) Token: 0x060041FE RID: 16894 RVA: 0x0006D228 File Offset: 0x0006B428
	// (set) Token: 0x060041FD RID: 16893 RVA: 0x0006D20D File Offset: 0x0006B40D
	public string transactionId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_transactionId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTransactionCatalogItemRequest_transactionId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060041FF RID: 16895 RVA: 0x0006D242 File Offset: 0x0006B442
	public UpdateTransactionCatalogItemRequest() : this(MothershipApiPINVOKE.new_UpdateTransactionCatalogItemRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005FA RID: 1530
	private HandleRef swigCPtr;
}
