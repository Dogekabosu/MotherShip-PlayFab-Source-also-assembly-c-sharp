using System;
using System.Runtime.InteropServices;

// Token: 0x020002B8 RID: 696
public class UpdateTransactionCatalogItemSunsetStatusRequest : MothershipRequest
{
	// Token: 0x06004219 RID: 16921 RVA: 0x0006D7E7 File Offset: 0x0006B9E7
	internal UpdateTransactionCatalogItemSunsetStatusRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600421A RID: 16922 RVA: 0x0006D803 File Offset: 0x0006BA03
	internal static HandleRef getCPtr(UpdateTransactionCatalogItemSunsetStatusRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600421B RID: 16923 RVA: 0x0006D81A File Offset: 0x0006BA1A
	internal static HandleRef swigRelease(UpdateTransactionCatalogItemSunsetStatusRequest obj)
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

	// Token: 0x0600421C RID: 16924 RVA: 0x0006D854 File Offset: 0x0006BA54
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateTransactionCatalogItemSunsetStatusRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600421D RID: 16925 RVA: 0x0006D8D4 File Offset: 0x0006BAD4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000626 RID: 1574
	// (get) Token: 0x0600421F RID: 16927 RVA: 0x0006D90F File Offset: 0x0006BB0F
	// (set) Token: 0x0600421E RID: 16926 RVA: 0x0006D8F4 File Offset: 0x0006BAF4
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000627 RID: 1575
	// (get) Token: 0x06004221 RID: 16929 RVA: 0x0006D944 File Offset: 0x0006BB44
	// (set) Token: 0x06004220 RID: 16928 RVA: 0x0006D929 File Offset: 0x0006BB29
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000628 RID: 1576
	// (get) Token: 0x06004223 RID: 16931 RVA: 0x0006D979 File Offset: 0x0006BB79
	// (set) Token: 0x06004222 RID: 16930 RVA: 0x0006D95E File Offset: 0x0006BB5E
	public string transactionId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusRequest_transactionId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusRequest_transactionId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000629 RID: 1577
	// (get) Token: 0x06004225 RID: 16933 RVA: 0x0006D9AE File Offset: 0x0006BBAE
	// (set) Token: 0x06004224 RID: 16932 RVA: 0x0006D993 File Offset: 0x0006BB93
	public bool sunset
	{
		get
		{
			bool result = MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusRequest_sunset_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusRequest_sunset_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004226 RID: 16934 RVA: 0x0006D9C8 File Offset: 0x0006BBC8
	public UpdateTransactionCatalogItemSunsetStatusRequest() : this(MothershipApiPINVOKE.new_UpdateTransactionCatalogItemSunsetStatusRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000601 RID: 1537
	private HandleRef swigCPtr;
}
