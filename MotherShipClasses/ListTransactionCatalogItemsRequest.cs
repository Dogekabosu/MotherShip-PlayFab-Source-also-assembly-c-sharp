using System;
using System.Runtime.InteropServices;

// Token: 0x0200015F RID: 351
public class ListTransactionCatalogItemsRequest : MothershipRequest
{
	// Token: 0x06001097 RID: 4247 RVA: 0x00033CE7 File Offset: 0x00031EE7
	internal ListTransactionCatalogItemsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListTransactionCatalogItemsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x00033D03 File Offset: 0x00031F03
	internal static HandleRef getCPtr(ListTransactionCatalogItemsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001099 RID: 4249 RVA: 0x00033D1A File Offset: 0x00031F1A
	internal static HandleRef swigRelease(ListTransactionCatalogItemsRequest obj)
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

	// Token: 0x0600109A RID: 4250 RVA: 0x00033D54 File Offset: 0x00031F54
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListTransactionCatalogItemsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600109B RID: 4251 RVA: 0x00033DD4 File Offset: 0x00031FD4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListTransactionCatalogItemsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700024D RID: 589
	// (get) Token: 0x0600109D RID: 4253 RVA: 0x00033E0F File Offset: 0x0003200F
	// (set) Token: 0x0600109C RID: 4252 RVA: 0x00033DF4 File Offset: 0x00031FF4
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListTransactionCatalogItemsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListTransactionCatalogItemsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700024E RID: 590
	// (get) Token: 0x0600109F RID: 4255 RVA: 0x00033E44 File Offset: 0x00032044
	// (set) Token: 0x0600109E RID: 4254 RVA: 0x00033E29 File Offset: 0x00032029
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListTransactionCatalogItemsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListTransactionCatalogItemsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060010A0 RID: 4256 RVA: 0x00033E5E File Offset: 0x0003205E
	public ListTransactionCatalogItemsRequest() : this(MothershipApiPINVOKE.new_ListTransactionCatalogItemsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400032B RID: 811
	private HandleRef swigCPtr;
}
