using System;
using System.Runtime.InteropServices;

// Token: 0x020002A2 RID: 674
public class UpdateQuestConfigRequest : MothershipRequest
{
	// Token: 0x06004129 RID: 16681 RVA: 0x0006AA3C File Offset: 0x00068C3C
	internal UpdateQuestConfigRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateQuestConfigRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600412A RID: 16682 RVA: 0x0006AA58 File Offset: 0x00068C58
	internal static HandleRef getCPtr(UpdateQuestConfigRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600412B RID: 16683 RVA: 0x0006AA6F File Offset: 0x00068C6F
	internal static HandleRef swigRelease(UpdateQuestConfigRequest obj)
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

	// Token: 0x0600412C RID: 16684 RVA: 0x0006AAA8 File Offset: 0x00068CA8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateQuestConfigRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600412D RID: 16685 RVA: 0x0006AB28 File Offset: 0x00068D28
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateQuestConfigRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005FF RID: 1535
	// (get) Token: 0x0600412F RID: 16687 RVA: 0x0006AB63 File Offset: 0x00068D63
	// (set) Token: 0x0600412E RID: 16686 RVA: 0x0006AB48 File Offset: 0x00068D48
	public bool enabled
	{
		get
		{
			bool result = MothershipApiPINVOKE.UpdateQuestConfigRequest_enabled_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateQuestConfigRequest_enabled_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000600 RID: 1536
	// (get) Token: 0x06004131 RID: 16689 RVA: 0x0006AB98 File Offset: 0x00068D98
	// (set) Token: 0x06004130 RID: 16688 RVA: 0x0006AB7D File Offset: 0x00068D7D
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateQuestConfigRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateQuestConfigRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000601 RID: 1537
	// (get) Token: 0x06004133 RID: 16691 RVA: 0x0006ABCD File Offset: 0x00068DCD
	// (set) Token: 0x06004132 RID: 16690 RVA: 0x0006ABB2 File Offset: 0x00068DB2
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateQuestConfigRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateQuestConfigRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000602 RID: 1538
	// (get) Token: 0x06004135 RID: 16693 RVA: 0x0006AC02 File Offset: 0x00068E02
	// (set) Token: 0x06004134 RID: 16692 RVA: 0x0006ABE7 File Offset: 0x00068DE7
	public string appId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateQuestConfigRequest_appId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateQuestConfigRequest_appId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000603 RID: 1539
	// (get) Token: 0x06004137 RID: 16695 RVA: 0x0006AC37 File Offset: 0x00068E37
	// (set) Token: 0x06004136 RID: 16694 RVA: 0x0006AC1C File Offset: 0x00068E1C
	public string appSecret
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateQuestConfigRequest_appSecret_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateQuestConfigRequest_appSecret_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004138 RID: 16696 RVA: 0x0006AC51 File Offset: 0x00068E51
	public UpdateQuestConfigRequest() : this(MothershipApiPINVOKE.new_UpdateQuestConfigRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005D6 RID: 1494
	private HandleRef swigCPtr;
}
