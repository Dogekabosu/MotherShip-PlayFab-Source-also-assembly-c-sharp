using System;
using System.Runtime.InteropServices;

// Token: 0x02000283 RID: 643
public class UpdateEnvRequiredTagsRequest : MothershipRequest
{
	// Token: 0x06003FD1 RID: 16337 RVA: 0x000667FB File Offset: 0x000649FB
	internal UpdateEnvRequiredTagsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateEnvRequiredTagsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003FD2 RID: 16338 RVA: 0x00066817 File Offset: 0x00064A17
	internal static HandleRef getCPtr(UpdateEnvRequiredTagsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003FD3 RID: 16339 RVA: 0x0006682E File Offset: 0x00064A2E
	internal static HandleRef swigRelease(UpdateEnvRequiredTagsRequest obj)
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

	// Token: 0x06003FD4 RID: 16340 RVA: 0x00066868 File Offset: 0x00064A68
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateEnvRequiredTagsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003FD5 RID: 16341 RVA: 0x000668E8 File Offset: 0x00064AE8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateEnvRequiredTagsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005C5 RID: 1477
	// (get) Token: 0x06003FD7 RID: 16343 RVA: 0x00066923 File Offset: 0x00064B23
	// (set) Token: 0x06003FD6 RID: 16342 RVA: 0x00066908 File Offset: 0x00064B08
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateEnvRequiredTagsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateEnvRequiredTagsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005C6 RID: 1478
	// (get) Token: 0x06003FD9 RID: 16345 RVA: 0x00066958 File Offset: 0x00064B58
	// (set) Token: 0x06003FD8 RID: 16344 RVA: 0x0006693D File Offset: 0x00064B3D
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateEnvRequiredTagsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateEnvRequiredTagsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005C7 RID: 1479
	// (get) Token: 0x06003FDB RID: 16347 RVA: 0x00066994 File Offset: 0x00064B94
	// (set) Token: 0x06003FDA RID: 16346 RVA: 0x00066972 File Offset: 0x00064B72
	public StringVector tags
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateEnvRequiredTagsRequest_tags_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateEnvRequiredTagsRequest_tags_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003FDC RID: 16348 RVA: 0x000669D1 File Offset: 0x00064BD1
	public UpdateEnvRequiredTagsRequest() : this(MothershipApiPINVOKE.new_UpdateEnvRequiredTagsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000596 RID: 1430
	private HandleRef swigCPtr;
}
