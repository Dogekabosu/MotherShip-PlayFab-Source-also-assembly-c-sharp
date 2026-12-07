using System;
using System.Runtime.InteropServices;

// Token: 0x0200007E RID: 126
public class DeleteAccountLinkRequest : MothershipRequest
{
	// Token: 0x06000631 RID: 1585 RVA: 0x00014370 File Offset: 0x00012570
	internal DeleteAccountLinkRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteAccountLinkRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000632 RID: 1586 RVA: 0x0001438C File Offset: 0x0001258C
	internal static HandleRef getCPtr(DeleteAccountLinkRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000633 RID: 1587 RVA: 0x000143A3 File Offset: 0x000125A3
	internal static HandleRef swigRelease(DeleteAccountLinkRequest obj)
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

	// Token: 0x06000634 RID: 1588 RVA: 0x000143DC File Offset: 0x000125DC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteAccountLinkRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000635 RID: 1589 RVA: 0x0001445C File Offset: 0x0001265C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.DeleteAccountLinkRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x06000637 RID: 1591 RVA: 0x00014497 File Offset: 0x00012697
	// (set) Token: 0x06000636 RID: 1590 RVA: 0x0001447C File Offset: 0x0001267C
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteAccountLinkRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteAccountLinkRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x06000639 RID: 1593 RVA: 0x000144CC File Offset: 0x000126CC
	// (set) Token: 0x06000638 RID: 1592 RVA: 0x000144B1 File Offset: 0x000126B1
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteAccountLinkRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteAccountLinkRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x0600063B RID: 1595 RVA: 0x00014501 File Offset: 0x00012701
	// (set) Token: 0x0600063A RID: 1594 RVA: 0x000144E6 File Offset: 0x000126E6
	public string player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteAccountLinkRequest_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteAccountLinkRequest_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000F5 RID: 245
	// (get) Token: 0x0600063D RID: 1597 RVA: 0x00014536 File Offset: 0x00012736
	// (set) Token: 0x0600063C RID: 1596 RVA: 0x0001451B File Offset: 0x0001271B
	public string link_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteAccountLinkRequest_link_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteAccountLinkRequest_link_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600063E RID: 1598 RVA: 0x00014550 File Offset: 0x00012750
	public DeleteAccountLinkRequest() : this(MothershipApiPINVOKE.new_DeleteAccountLinkRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000135 RID: 309
	private HandleRef swigCPtr;
}
