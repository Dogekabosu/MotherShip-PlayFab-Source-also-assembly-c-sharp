using System;
using System.Runtime.InteropServices;

// Token: 0x02000028 RID: 40
public class ChangeCommitStatusOfOfferBindingsRequest : MothershipRequest
{
	// Token: 0x0600023E RID: 574 RVA: 0x000084D8 File Offset: 0x000066D8
	internal ChangeCommitStatusOfOfferBindingsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x000084F4 File Offset: 0x000066F4
	internal static HandleRef getCPtr(ChangeCommitStatusOfOfferBindingsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x0000850B File Offset: 0x0000670B
	internal static HandleRef swigRelease(ChangeCommitStatusOfOfferBindingsRequest obj)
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

	// Token: 0x06000241 RID: 577 RVA: 0x00008544 File Offset: 0x00006744
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ChangeCommitStatusOfOfferBindingsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000242 RID: 578 RVA: 0x000085C4 File Offset: 0x000067C4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x06000244 RID: 580 RVA: 0x000085FF File Offset: 0x000067FF
	// (set) Token: 0x06000243 RID: 579 RVA: 0x000085E4 File Offset: 0x000067E4
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700004F RID: 79
	// (get) Token: 0x06000246 RID: 582 RVA: 0x00008634 File Offset: 0x00006834
	// (set) Token: 0x06000245 RID: 581 RVA: 0x00008619 File Offset: 0x00006819
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000050 RID: 80
	// (get) Token: 0x06000248 RID: 584 RVA: 0x00008669 File Offset: 0x00006869
	// (set) Token: 0x06000247 RID: 583 RVA: 0x0000864E File Offset: 0x0000684E
	public string deploymentId
	{
		get
		{
			string result = MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000051 RID: 81
	// (get) Token: 0x0600024A RID: 586 RVA: 0x0000869E File Offset: 0x0000689E
	// (set) Token: 0x06000249 RID: 585 RVA: 0x00008683 File Offset: 0x00006883
	public string display_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsRequest_display_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsRequest_display_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x0600024C RID: 588 RVA: 0x000086D3 File Offset: 0x000068D3
	// (set) Token: 0x0600024B RID: 587 RVA: 0x000086B8 File Offset: 0x000068B8
	public bool committed
	{
		get
		{
			bool result = MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsRequest_committed_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsRequest_committed_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600024D RID: 589 RVA: 0x000086ED File Offset: 0x000068ED
	public ChangeCommitStatusOfOfferBindingsRequest() : this(MothershipApiPINVOKE.new_ChangeCommitStatusOfOfferBindingsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400005B RID: 91
	private HandleRef swigCPtr;

	// Token: 0x0400005C RID: 92
	public static readonly string committed_name = MothershipApiPINVOKE.ChangeCommitStatusOfOfferBindingsRequest_committed_name_get();
}
