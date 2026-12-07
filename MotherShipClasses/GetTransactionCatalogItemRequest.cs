using System;
using System.Runtime.InteropServices;

// Token: 0x020000F6 RID: 246
public class GetTransactionCatalogItemRequest : MothershipRequest
{
	// Token: 0x06000B01 RID: 2817 RVA: 0x000238EB File Offset: 0x00021AEB
	internal GetTransactionCatalogItemRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetTransactionCatalogItemRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B02 RID: 2818 RVA: 0x00023907 File Offset: 0x00021B07
	internal static HandleRef getCPtr(GetTransactionCatalogItemRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B03 RID: 2819 RVA: 0x0002391E File Offset: 0x00021B1E
	internal static HandleRef swigRelease(GetTransactionCatalogItemRequest obj)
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

	// Token: 0x06000B04 RID: 2820 RVA: 0x00023958 File Offset: 0x00021B58
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetTransactionCatalogItemRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000B05 RID: 2821 RVA: 0x000239D8 File Offset: 0x00021BD8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetTransactionCatalogItemRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x06000B07 RID: 2823 RVA: 0x00023A13 File Offset: 0x00021C13
	// (set) Token: 0x06000B06 RID: 2822 RVA: 0x000239F8 File Offset: 0x00021BF8
	public string titleId
	{
		get
		{
			string transactionCatalogItemRequest_titleId_get = MothershipApiPINVOKE.GetTransactionCatalogItemRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return transactionCatalogItemRequest_titleId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetTransactionCatalogItemRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x06000B09 RID: 2825 RVA: 0x00023A48 File Offset: 0x00021C48
	// (set) Token: 0x06000B08 RID: 2824 RVA: 0x00023A2D File Offset: 0x00021C2D
	public string envId
	{
		get
		{
			string transactionCatalogItemRequest_envId_get = MothershipApiPINVOKE.GetTransactionCatalogItemRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return transactionCatalogItemRequest_envId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetTransactionCatalogItemRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700018A RID: 394
	// (get) Token: 0x06000B0B RID: 2827 RVA: 0x00023A7D File Offset: 0x00021C7D
	// (set) Token: 0x06000B0A RID: 2826 RVA: 0x00023A62 File Offset: 0x00021C62
	public string transactionId
	{
		get
		{
			string transactionCatalogItemRequest_transactionId_get = MothershipApiPINVOKE.GetTransactionCatalogItemRequest_transactionId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return transactionCatalogItemRequest_transactionId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetTransactionCatalogItemRequest_transactionId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000B0C RID: 2828 RVA: 0x00023A97 File Offset: 0x00021C97
	public GetTransactionCatalogItemRequest() : this(MothershipApiPINVOKE.new_GetTransactionCatalogItemRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000248 RID: 584
	private HandleRef swigCPtr;
}
