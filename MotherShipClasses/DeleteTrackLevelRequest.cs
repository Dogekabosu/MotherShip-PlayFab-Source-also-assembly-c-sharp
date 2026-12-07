using System;
using System.Runtime.InteropServices;

// Token: 0x02000095 RID: 149
public class DeleteTrackLevelRequest : MothershipRequest
{
	// Token: 0x0600071E RID: 1822 RVA: 0x00017294 File Offset: 0x00015494
	internal DeleteTrackLevelRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteTrackLevelRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600071F RID: 1823 RVA: 0x000172B0 File Offset: 0x000154B0
	internal static HandleRef getCPtr(DeleteTrackLevelRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000720 RID: 1824 RVA: 0x000172C7 File Offset: 0x000154C7
	internal static HandleRef swigRelease(DeleteTrackLevelRequest obj)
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

	// Token: 0x06000721 RID: 1825 RVA: 0x00017300 File Offset: 0x00015500
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteTrackLevelRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000722 RID: 1826 RVA: 0x00017380 File Offset: 0x00015580
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.DeleteTrackLevelRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000113 RID: 275
	// (get) Token: 0x06000724 RID: 1828 RVA: 0x000173BB File Offset: 0x000155BB
	// (set) Token: 0x06000723 RID: 1827 RVA: 0x000173A0 File Offset: 0x000155A0
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteTrackLevelRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteTrackLevelRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x06000726 RID: 1830 RVA: 0x000173F0 File Offset: 0x000155F0
	// (set) Token: 0x06000725 RID: 1829 RVA: 0x000173D5 File Offset: 0x000155D5
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteTrackLevelRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteTrackLevelRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000115 RID: 277
	// (get) Token: 0x06000728 RID: 1832 RVA: 0x00017425 File Offset: 0x00015625
	// (set) Token: 0x06000727 RID: 1831 RVA: 0x0001740A File Offset: 0x0001560A
	public string trackId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteTrackLevelRequest_trackId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteTrackLevelRequest_trackId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000116 RID: 278
	// (get) Token: 0x0600072A RID: 1834 RVA: 0x0001745A File Offset: 0x0001565A
	// (set) Token: 0x06000729 RID: 1833 RVA: 0x0001743F File Offset: 0x0001563F
	public string levelId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteTrackLevelRequest_levelId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteTrackLevelRequest_levelId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600072B RID: 1835 RVA: 0x00017474 File Offset: 0x00015674
	public DeleteTrackLevelRequest() : this(MothershipApiPINVOKE.new_DeleteTrackLevelRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000168 RID: 360
	private HandleRef swigCPtr;
}
