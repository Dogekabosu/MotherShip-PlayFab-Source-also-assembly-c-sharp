using System;
using System.Runtime.InteropServices;

// Token: 0x0200011B RID: 283
public class ListAccountAssociationsRequest : MothershipRequest
{
	// Token: 0x06000D4A RID: 3402 RVA: 0x00029E33 File Offset: 0x00028033
	internal ListAccountAssociationsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListAccountAssociationsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000D4B RID: 3403 RVA: 0x00029E4F File Offset: 0x0002804F
	internal static HandleRef getCPtr(ListAccountAssociationsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000D4C RID: 3404 RVA: 0x00029E66 File Offset: 0x00028066
	internal static HandleRef swigRelease(ListAccountAssociationsRequest obj)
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

	// Token: 0x06000D4D RID: 3405 RVA: 0x00029EA0 File Offset: 0x000280A0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListAccountAssociationsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000D4E RID: 3406 RVA: 0x00029F20 File Offset: 0x00028120
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListAccountAssociationsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170001DD RID: 477
	// (get) Token: 0x06000D50 RID: 3408 RVA: 0x00029F5B File Offset: 0x0002815B
	// (set) Token: 0x06000D4F RID: 3407 RVA: 0x00029F40 File Offset: 0x00028140
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListAccountAssociationsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListAccountAssociationsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001DE RID: 478
	// (get) Token: 0x06000D52 RID: 3410 RVA: 0x00029F90 File Offset: 0x00028190
	// (set) Token: 0x06000D51 RID: 3409 RVA: 0x00029F75 File Offset: 0x00028175
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListAccountAssociationsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListAccountAssociationsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001DF RID: 479
	// (get) Token: 0x06000D54 RID: 3412 RVA: 0x00029FC5 File Offset: 0x000281C5
	// (set) Token: 0x06000D53 RID: 3411 RVA: 0x00029FAA File Offset: 0x000281AA
	public string playerId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListAccountAssociationsRequest_playerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListAccountAssociationsRequest_playerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000D55 RID: 3413 RVA: 0x00029FDF File Offset: 0x000281DF
	public ListAccountAssociationsRequest() : this(MothershipApiPINVOKE.new_ListAccountAssociationsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400029C RID: 668
	private HandleRef swigCPtr;
}
