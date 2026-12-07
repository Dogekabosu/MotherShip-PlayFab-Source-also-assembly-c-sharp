using System;
using System.Runtime.InteropServices;

// Token: 0x020000D7 RID: 215
public class GetProgressionTrackBindingsRequest : MothershipRequest
{
	// Token: 0x060009D0 RID: 2512 RVA: 0x0001F9FC File Offset: 0x0001DBFC
	internal GetProgressionTrackBindingsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetProgressionTrackBindingsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060009D1 RID: 2513 RVA: 0x0001FA18 File Offset: 0x0001DC18
	internal static HandleRef getCPtr(GetProgressionTrackBindingsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060009D2 RID: 2514 RVA: 0x0001FA2F File Offset: 0x0001DC2F
	internal static HandleRef swigRelease(GetProgressionTrackBindingsRequest obj)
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

	// Token: 0x060009D3 RID: 2515 RVA: 0x0001FA68 File Offset: 0x0001DC68
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetProgressionTrackBindingsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060009D4 RID: 2516 RVA: 0x0001FAE8 File Offset: 0x0001DCE8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetProgressionTrackBindingsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x060009D6 RID: 2518 RVA: 0x0001FB23 File Offset: 0x0001DD23
	// (set) Token: 0x060009D5 RID: 2517 RVA: 0x0001FB08 File Offset: 0x0001DD08
	public string titleId
	{
		get
		{
			string progressionTrackBindingsRequest_titleId_get = MothershipApiPINVOKE.GetProgressionTrackBindingsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTrackBindingsRequest_titleId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTrackBindingsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x060009D8 RID: 2520 RVA: 0x0001FB58 File Offset: 0x0001DD58
	// (set) Token: 0x060009D7 RID: 2519 RVA: 0x0001FB3D File Offset: 0x0001DD3D
	public string envId
	{
		get
		{
			string progressionTrackBindingsRequest_envId_get = MothershipApiPINVOKE.GetProgressionTrackBindingsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTrackBindingsRequest_envId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTrackBindingsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000169 RID: 361
	// (get) Token: 0x060009DA RID: 2522 RVA: 0x0001FB8D File Offset: 0x0001DD8D
	// (set) Token: 0x060009D9 RID: 2521 RVA: 0x0001FB72 File Offset: 0x0001DD72
	public string deploymentId
	{
		get
		{
			string progressionTrackBindingsRequest_deploymentId_get = MothershipApiPINVOKE.GetProgressionTrackBindingsRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTrackBindingsRequest_deploymentId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTrackBindingsRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x060009DC RID: 2524 RVA: 0x0001FBC2 File Offset: 0x0001DDC2
	// (set) Token: 0x060009DB RID: 2523 RVA: 0x0001FBA7 File Offset: 0x0001DDA7
	public string trackId
	{
		get
		{
			string progressionTrackBindingsRequest_trackId_get = MothershipApiPINVOKE.GetProgressionTrackBindingsRequest_trackId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTrackBindingsRequest_trackId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTrackBindingsRequest_trackId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060009DD RID: 2525 RVA: 0x0001FBDC File Offset: 0x0001DDDC
	public GetProgressionTrackBindingsRequest() : this(MothershipApiPINVOKE.new_GetProgressionTrackBindingsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000200 RID: 512
	private HandleRef swigCPtr;
}
