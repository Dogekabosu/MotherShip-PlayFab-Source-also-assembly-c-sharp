using System;
using System.Runtime.InteropServices;

// Token: 0x02000088 RID: 136
public class DeleteProgressionTreeBindingsRequest : MothershipRequest
{
	// Token: 0x0600069E RID: 1694 RVA: 0x000158C0 File Offset: 0x00013AC0
	internal DeleteProgressionTreeBindingsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteProgressionTreeBindingsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600069F RID: 1695 RVA: 0x000158DC File Offset: 0x00013ADC
	internal static HandleRef getCPtr(DeleteProgressionTreeBindingsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x000158F3 File Offset: 0x00013AF3
	internal static HandleRef swigRelease(DeleteProgressionTreeBindingsRequest obj)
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

	// Token: 0x060006A1 RID: 1697 RVA: 0x0001592C File Offset: 0x00013B2C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteProgressionTreeBindingsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x000159AC File Offset: 0x00013BAC
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.DeleteProgressionTreeBindingsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000103 RID: 259
	// (get) Token: 0x060006A4 RID: 1700 RVA: 0x000159E7 File Offset: 0x00013BE7
	// (set) Token: 0x060006A3 RID: 1699 RVA: 0x000159CC File Offset: 0x00013BCC
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteProgressionTreeBindingsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteProgressionTreeBindingsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000104 RID: 260
	// (get) Token: 0x060006A6 RID: 1702 RVA: 0x00015A1C File Offset: 0x00013C1C
	// (set) Token: 0x060006A5 RID: 1701 RVA: 0x00015A01 File Offset: 0x00013C01
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteProgressionTreeBindingsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteProgressionTreeBindingsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000105 RID: 261
	// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00015A51 File Offset: 0x00013C51
	// (set) Token: 0x060006A7 RID: 1703 RVA: 0x00015A36 File Offset: 0x00013C36
	public string deploymentId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteProgressionTreeBindingsRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteProgressionTreeBindingsRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000106 RID: 262
	// (get) Token: 0x060006AA RID: 1706 RVA: 0x00015A86 File Offset: 0x00013C86
	// (set) Token: 0x060006A9 RID: 1705 RVA: 0x00015A6B File Offset: 0x00013C6B
	public string treeId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteProgressionTreeBindingsRequest_treeId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteProgressionTreeBindingsRequest_treeId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060006AB RID: 1707 RVA: 0x00015AA0 File Offset: 0x00013CA0
	public DeleteProgressionTreeBindingsRequest() : this(MothershipApiPINVOKE.new_DeleteProgressionTreeBindingsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400014C RID: 332
	private HandleRef swigCPtr;
}
