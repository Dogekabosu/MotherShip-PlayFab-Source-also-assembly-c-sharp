using System;
using System.Runtime.InteropServices;

// Token: 0x02000070 RID: 112
public class CreateTrackLevelRequest : MothershipRequest
{
	// Token: 0x0600058E RID: 1422 RVA: 0x00012528 File Offset: 0x00010728
	internal CreateTrackLevelRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateTrackLevelRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600058F RID: 1423 RVA: 0x00012544 File Offset: 0x00010744
	internal static HandleRef getCPtr(CreateTrackLevelRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000590 RID: 1424 RVA: 0x0001255B File Offset: 0x0001075B
	internal static HandleRef swigRelease(CreateTrackLevelRequest obj)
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

	// Token: 0x06000591 RID: 1425 RVA: 0x00012594 File Offset: 0x00010794
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateTrackLevelRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000592 RID: 1426 RVA: 0x00012614 File Offset: 0x00010814
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateTrackLevelRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x06000594 RID: 1428 RVA: 0x0001264F File Offset: 0x0001084F
	// (set) Token: 0x06000593 RID: 1427 RVA: 0x00012634 File Offset: 0x00010834
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTrackLevelRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTrackLevelRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x06000596 RID: 1430 RVA: 0x00012684 File Offset: 0x00010884
	// (set) Token: 0x06000595 RID: 1429 RVA: 0x00012669 File Offset: 0x00010869
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTrackLevelRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTrackLevelRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x06000598 RID: 1432 RVA: 0x000126B9 File Offset: 0x000108B9
	// (set) Token: 0x06000597 RID: 1431 RVA: 0x0001269E File Offset: 0x0001089E
	public string trackId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTrackLevelRequest_trackId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTrackLevelRequest_trackId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x0600059A RID: 1434 RVA: 0x000126EE File Offset: 0x000108EE
	// (set) Token: 0x06000599 RID: 1433 RVA: 0x000126D3 File Offset: 0x000108D3
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTrackLevelRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTrackLevelRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x0600059C RID: 1436 RVA: 0x00012723 File Offset: 0x00010923
	// (set) Token: 0x0600059B RID: 1435 RVA: 0x00012708 File Offset: 0x00010908
	public int progressionAmount
	{
		get
		{
			int result = MothershipApiPINVOKE.CreateTrackLevelRequest_progressionAmount_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTrackLevelRequest_progressionAmount_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600059D RID: 1437 RVA: 0x0001273D File Offset: 0x0001093D
	public CreateTrackLevelRequest() : this(MothershipApiPINVOKE.new_CreateTrackLevelRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000118 RID: 280
	private HandleRef swigCPtr;
}
