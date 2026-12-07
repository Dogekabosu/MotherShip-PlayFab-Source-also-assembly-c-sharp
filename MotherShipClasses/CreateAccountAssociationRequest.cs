using System;
using System.Runtime.InteropServices;

// Token: 0x02000038 RID: 56
public class CreateAccountAssociationRequest : MothershipRequest
{
	// Token: 0x06000309 RID: 777 RVA: 0x0000AC23 File Offset: 0x00008E23
	internal CreateAccountAssociationRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateAccountAssociationRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600030A RID: 778 RVA: 0x0000AC3F File Offset: 0x00008E3F
	internal static HandleRef getCPtr(CreateAccountAssociationRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600030B RID: 779 RVA: 0x0000AC56 File Offset: 0x00008E56
	internal static HandleRef swigRelease(CreateAccountAssociationRequest obj)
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

	// Token: 0x0600030C RID: 780 RVA: 0x0000AC90 File Offset: 0x00008E90
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateAccountAssociationRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600030D RID: 781 RVA: 0x0000AD10 File Offset: 0x00008F10
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateAccountAssociationRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x0600030F RID: 783 RVA: 0x0000AD4B File Offset: 0x00008F4B
	// (set) Token: 0x0600030E RID: 782 RVA: 0x0000AD30 File Offset: 0x00008F30
	public string ExternalServiceName
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateAccountAssociationRequest_ExternalServiceName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateAccountAssociationRequest_ExternalServiceName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000064 RID: 100
	// (get) Token: 0x06000311 RID: 785 RVA: 0x0000AD80 File Offset: 0x00008F80
	// (set) Token: 0x06000310 RID: 784 RVA: 0x0000AD65 File Offset: 0x00008F65
	public string ExternalServiceOrgScopedId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateAccountAssociationRequest_ExternalServiceOrgScopedId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateAccountAssociationRequest_ExternalServiceOrgScopedId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000065 RID: 101
	// (get) Token: 0x06000313 RID: 787 RVA: 0x0000ADB5 File Offset: 0x00008FB5
	// (set) Token: 0x06000312 RID: 786 RVA: 0x0000AD9A File Offset: 0x00008F9A
	public string ExternalServiceUserId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateAccountAssociationRequest_ExternalServiceUserId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateAccountAssociationRequest_ExternalServiceUserId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000066 RID: 102
	// (get) Token: 0x06000315 RID: 789 RVA: 0x0000ADEA File Offset: 0x00008FEA
	// (set) Token: 0x06000314 RID: 788 RVA: 0x0000ADCF File Offset: 0x00008FCF
	public string ExternalServiceUserName
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateAccountAssociationRequest_ExternalServiceUserName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateAccountAssociationRequest_ExternalServiceUserName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000067 RID: 103
	// (get) Token: 0x06000317 RID: 791 RVA: 0x0000AE1F File Offset: 0x0000901F
	// (set) Token: 0x06000316 RID: 790 RVA: 0x0000AE04 File Offset: 0x00009004
	public string MothershipPlayerId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateAccountAssociationRequest_MothershipPlayerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateAccountAssociationRequest_MothershipPlayerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000318 RID: 792 RVA: 0x0000AE39 File Offset: 0x00009039
	public CreateAccountAssociationRequest() : this(MothershipApiPINVOKE.new_CreateAccountAssociationRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000085 RID: 133
	private HandleRef swigCPtr;
}
