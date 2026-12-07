using System;
using System.Runtime.InteropServices;

// Token: 0x02000081 RID: 129
public class DeleteMothershipTitleDataRequest : MothershipRequest
{
	// Token: 0x06000652 RID: 1618 RVA: 0x000149BC File Offset: 0x00012BBC
	internal DeleteMothershipTitleDataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteMothershipTitleDataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000653 RID: 1619 RVA: 0x000149D8 File Offset: 0x00012BD8
	internal static HandleRef getCPtr(DeleteMothershipTitleDataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000654 RID: 1620 RVA: 0x000149EF File Offset: 0x00012BEF
	internal static HandleRef swigRelease(DeleteMothershipTitleDataRequest obj)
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

	// Token: 0x06000655 RID: 1621 RVA: 0x00014A28 File Offset: 0x00012C28
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteMothershipTitleDataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000656 RID: 1622 RVA: 0x00014AA8 File Offset: 0x00012CA8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.DeleteMothershipTitleDataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x06000658 RID: 1624 RVA: 0x00014AE3 File Offset: 0x00012CE3
	// (set) Token: 0x06000657 RID: 1623 RVA: 0x00014AC8 File Offset: 0x00012CC8
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteMothershipTitleDataRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteMothershipTitleDataRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x0600065A RID: 1626 RVA: 0x00014B18 File Offset: 0x00012D18
	// (set) Token: 0x06000659 RID: 1625 RVA: 0x00014AFD File Offset: 0x00012CFD
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteMothershipTitleDataRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteMothershipTitleDataRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x0600065C RID: 1628 RVA: 0x00014B4D File Offset: 0x00012D4D
	// (set) Token: 0x0600065B RID: 1627 RVA: 0x00014B32 File Offset: 0x00012D32
	public string deployment_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteMothershipTitleDataRequest_deployment_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteMothershipTitleDataRequest_deployment_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000FA RID: 250
	// (get) Token: 0x0600065E RID: 1630 RVA: 0x00014B82 File Offset: 0x00012D82
	// (set) Token: 0x0600065D RID: 1629 RVA: 0x00014B67 File Offset: 0x00012D67
	public string key
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteMothershipTitleDataRequest_key_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteMothershipTitleDataRequest_key_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600065F RID: 1631 RVA: 0x00014B9C File Offset: 0x00012D9C
	public DeleteMothershipTitleDataRequest() : this(MothershipApiPINVOKE.new_DeleteMothershipTitleDataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400013C RID: 316
	private HandleRef swigCPtr;
}
