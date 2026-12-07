using System;
using System.Runtime.InteropServices;

// Token: 0x0200014E RID: 334
public class ListProgressionTracksRequest : MothershipRequest
{
	// Token: 0x06000FCE RID: 4046 RVA: 0x000316B8 File Offset: 0x0002F8B8
	internal ListProgressionTracksRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListProgressionTracksRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000FCF RID: 4047 RVA: 0x000316D4 File Offset: 0x0002F8D4
	internal static HandleRef getCPtr(ListProgressionTracksRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000FD0 RID: 4048 RVA: 0x000316EB File Offset: 0x0002F8EB
	internal static HandleRef swigRelease(ListProgressionTracksRequest obj)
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

	// Token: 0x06000FD1 RID: 4049 RVA: 0x00031724 File Offset: 0x0002F924
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListProgressionTracksRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000FD2 RID: 4050 RVA: 0x000317A4 File Offset: 0x0002F9A4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListProgressionTracksRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000236 RID: 566
	// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x000317DF File Offset: 0x0002F9DF
	// (set) Token: 0x06000FD3 RID: 4051 RVA: 0x000317C4 File Offset: 0x0002F9C4
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListProgressionTracksRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListProgressionTracksRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000237 RID: 567
	// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x00031814 File Offset: 0x0002FA14
	// (set) Token: 0x06000FD5 RID: 4053 RVA: 0x000317F9 File Offset: 0x0002F9F9
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListProgressionTracksRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListProgressionTracksRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000FD7 RID: 4055 RVA: 0x0003182E File Offset: 0x0002FA2E
	public ListProgressionTracksRequest() : this(MothershipApiPINVOKE.new_ListProgressionTracksRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000308 RID: 776
	private HandleRef swigCPtr;
}
