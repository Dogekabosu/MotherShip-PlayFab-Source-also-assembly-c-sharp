using System;
using System.Runtime.InteropServices;

// Token: 0x0200007B RID: 123
public class DeleteAccountAssociationRequest : MothershipRequest
{
	// Token: 0x06000613 RID: 1555 RVA: 0x00013D90 File Offset: 0x00011F90
	internal DeleteAccountAssociationRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteAccountAssociationRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000614 RID: 1556 RVA: 0x00013DAC File Offset: 0x00011FAC
	internal static HandleRef getCPtr(DeleteAccountAssociationRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000615 RID: 1557 RVA: 0x00013DC3 File Offset: 0x00011FC3
	internal static HandleRef swigRelease(DeleteAccountAssociationRequest obj)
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

	// Token: 0x06000616 RID: 1558 RVA: 0x00013DFC File Offset: 0x00011FFC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteAccountAssociationRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x00013E7C File Offset: 0x0001207C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.DeleteAccountAssociationRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000EE RID: 238
	// (get) Token: 0x06000619 RID: 1561 RVA: 0x00013EB7 File Offset: 0x000120B7
	// (set) Token: 0x06000618 RID: 1560 RVA: 0x00013E9C File Offset: 0x0001209C
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteAccountAssociationRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteAccountAssociationRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000EF RID: 239
	// (get) Token: 0x0600061B RID: 1563 RVA: 0x00013EEC File Offset: 0x000120EC
	// (set) Token: 0x0600061A RID: 1562 RVA: 0x00013ED1 File Offset: 0x000120D1
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteAccountAssociationRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteAccountAssociationRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x0600061D RID: 1565 RVA: 0x00013F21 File Offset: 0x00012121
	// (set) Token: 0x0600061C RID: 1564 RVA: 0x00013F06 File Offset: 0x00012106
	public string player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteAccountAssociationRequest_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteAccountAssociationRequest_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x0600061F RID: 1567 RVA: 0x00013F56 File Offset: 0x00012156
	// (set) Token: 0x0600061E RID: 1566 RVA: 0x00013F3B File Offset: 0x0001213B
	public string association_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteAccountAssociationRequest_association_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteAccountAssociationRequest_association_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000620 RID: 1568 RVA: 0x00013F70 File Offset: 0x00012170
	public DeleteAccountAssociationRequest() : this(MothershipApiPINVOKE.new_DeleteAccountAssociationRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400012F RID: 303
	private HandleRef swigCPtr;
}
