using System;
using System.Runtime.InteropServices;

// Token: 0x0200014C RID: 332
public class ListProgressionTrackBindingsRequest : MothershipRequest
{
	// Token: 0x06000FB9 RID: 4025 RVA: 0x00031270 File Offset: 0x0002F470
	internal ListProgressionTrackBindingsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListProgressionTrackBindingsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000FBA RID: 4026 RVA: 0x0003128C File Offset: 0x0002F48C
	internal static HandleRef getCPtr(ListProgressionTrackBindingsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000FBB RID: 4027 RVA: 0x000312A3 File Offset: 0x0002F4A3
	internal static HandleRef swigRelease(ListProgressionTrackBindingsRequest obj)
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

	// Token: 0x06000FBC RID: 4028 RVA: 0x000312DC File Offset: 0x0002F4DC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListProgressionTrackBindingsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000FBD RID: 4029 RVA: 0x0003135C File Offset: 0x0002F55C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListProgressionTrackBindingsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000233 RID: 563
	// (get) Token: 0x06000FBF RID: 4031 RVA: 0x00031397 File Offset: 0x0002F597
	// (set) Token: 0x06000FBE RID: 4030 RVA: 0x0003137C File Offset: 0x0002F57C
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListProgressionTrackBindingsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListProgressionTrackBindingsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000234 RID: 564
	// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x000313CC File Offset: 0x0002F5CC
	// (set) Token: 0x06000FC0 RID: 4032 RVA: 0x000313B1 File Offset: 0x0002F5B1
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListProgressionTrackBindingsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListProgressionTrackBindingsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000235 RID: 565
	// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x00031401 File Offset: 0x0002F601
	// (set) Token: 0x06000FC2 RID: 4034 RVA: 0x000313E6 File Offset: 0x0002F5E6
	public string deploymentId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListProgressionTrackBindingsRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListProgressionTrackBindingsRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000FC4 RID: 4036 RVA: 0x0003141B File Offset: 0x0002F61B
	public ListProgressionTrackBindingsRequest() : this(MothershipApiPINVOKE.new_ListProgressionTrackBindingsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000303 RID: 771
	private HandleRef swigCPtr;
}
