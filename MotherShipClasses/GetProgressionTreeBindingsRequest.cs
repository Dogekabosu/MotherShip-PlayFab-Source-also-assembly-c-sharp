using System;
using System.Runtime.InteropServices;

// Token: 0x020000DF RID: 223
public class GetProgressionTreeBindingsRequest : MothershipRequest
{
	// Token: 0x06000A24 RID: 2596 RVA: 0x00020B9C File Offset: 0x0001ED9C
	internal GetProgressionTreeBindingsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetProgressionTreeBindingsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A25 RID: 2597 RVA: 0x00020BB8 File Offset: 0x0001EDB8
	internal static HandleRef getCPtr(GetProgressionTreeBindingsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A26 RID: 2598 RVA: 0x00020BCF File Offset: 0x0001EDCF
	internal static HandleRef swigRelease(GetProgressionTreeBindingsRequest obj)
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

	// Token: 0x06000A27 RID: 2599 RVA: 0x00020C08 File Offset: 0x0001EE08
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetProgressionTreeBindingsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000A28 RID: 2600 RVA: 0x00020C88 File Offset: 0x0001EE88
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetProgressionTreeBindingsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000171 RID: 369
	// (get) Token: 0x06000A2A RID: 2602 RVA: 0x00020CC3 File Offset: 0x0001EEC3
	// (set) Token: 0x06000A29 RID: 2601 RVA: 0x00020CA8 File Offset: 0x0001EEA8
	public string titleId
	{
		get
		{
			string progressionTreeBindingsRequest_titleId_get = MothershipApiPINVOKE.GetProgressionTreeBindingsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTreeBindingsRequest_titleId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTreeBindingsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000172 RID: 370
	// (get) Token: 0x06000A2C RID: 2604 RVA: 0x00020CF8 File Offset: 0x0001EEF8
	// (set) Token: 0x06000A2B RID: 2603 RVA: 0x00020CDD File Offset: 0x0001EEDD
	public string envId
	{
		get
		{
			string progressionTreeBindingsRequest_envId_get = MothershipApiPINVOKE.GetProgressionTreeBindingsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTreeBindingsRequest_envId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTreeBindingsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000173 RID: 371
	// (get) Token: 0x06000A2E RID: 2606 RVA: 0x00020D2D File Offset: 0x0001EF2D
	// (set) Token: 0x06000A2D RID: 2605 RVA: 0x00020D12 File Offset: 0x0001EF12
	public string deploymentId
	{
		get
		{
			string progressionTreeBindingsRequest_deploymentId_get = MothershipApiPINVOKE.GetProgressionTreeBindingsRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTreeBindingsRequest_deploymentId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTreeBindingsRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000174 RID: 372
	// (get) Token: 0x06000A30 RID: 2608 RVA: 0x00020D62 File Offset: 0x0001EF62
	// (set) Token: 0x06000A2F RID: 2607 RVA: 0x00020D47 File Offset: 0x0001EF47
	public string treeId
	{
		get
		{
			string progressionTreeBindingsRequest_treeId_get = MothershipApiPINVOKE.GetProgressionTreeBindingsRequest_treeId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTreeBindingsRequest_treeId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTreeBindingsRequest_treeId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000A31 RID: 2609 RVA: 0x00020D7C File Offset: 0x0001EF7C
	public GetProgressionTreeBindingsRequest() : this(MothershipApiPINVOKE.new_GetProgressionTreeBindingsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000216 RID: 534
	private HandleRef swigCPtr;
}
