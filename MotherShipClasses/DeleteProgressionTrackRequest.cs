using System;
using System.Runtime.InteropServices;

// Token: 0x02000086 RID: 134
public class DeleteProgressionTrackRequest : MothershipRequest
{
	// Token: 0x06000689 RID: 1673 RVA: 0x00015478 File Offset: 0x00013678
	internal DeleteProgressionTrackRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteProgressionTrackRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600068A RID: 1674 RVA: 0x00015494 File Offset: 0x00013694
	internal static HandleRef getCPtr(DeleteProgressionTrackRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600068B RID: 1675 RVA: 0x000154AB File Offset: 0x000136AB
	internal static HandleRef swigRelease(DeleteProgressionTrackRequest obj)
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

	// Token: 0x0600068C RID: 1676 RVA: 0x000154E4 File Offset: 0x000136E4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteProgressionTrackRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600068D RID: 1677 RVA: 0x00015564 File Offset: 0x00013764
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.DeleteProgressionTrackRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000100 RID: 256
	// (get) Token: 0x0600068F RID: 1679 RVA: 0x0001559F File Offset: 0x0001379F
	// (set) Token: 0x0600068E RID: 1678 RVA: 0x00015584 File Offset: 0x00013784
	public string trackId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteProgressionTrackRequest_trackId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteProgressionTrackRequest_trackId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000101 RID: 257
	// (get) Token: 0x06000691 RID: 1681 RVA: 0x000155D4 File Offset: 0x000137D4
	// (set) Token: 0x06000690 RID: 1680 RVA: 0x000155B9 File Offset: 0x000137B9
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteProgressionTrackRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteProgressionTrackRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000102 RID: 258
	// (get) Token: 0x06000693 RID: 1683 RVA: 0x00015609 File Offset: 0x00013809
	// (set) Token: 0x06000692 RID: 1682 RVA: 0x000155EE File Offset: 0x000137EE
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteProgressionTrackRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteProgressionTrackRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x00015623 File Offset: 0x00013823
	public DeleteProgressionTrackRequest() : this(MothershipApiPINVOKE.new_DeleteProgressionTrackRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000147 RID: 327
	private HandleRef swigCPtr;
}
