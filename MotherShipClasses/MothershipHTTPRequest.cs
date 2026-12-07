using System;
using System.Runtime.InteropServices;

// Token: 0x0200019F RID: 415
public class MothershipHTTPRequest : IDisposable
{
	// Token: 0x060030AE RID: 12462 RVA: 0x0003FD31 File Offset: 0x0003DF31
	internal MothershipHTTPRequest(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060030AF RID: 12463 RVA: 0x0003FD4D File Offset: 0x0003DF4D
	internal static HandleRef getCPtr(MothershipHTTPRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060030B0 RID: 12464 RVA: 0x0003FD64 File Offset: 0x0003DF64
	internal static HandleRef swigRelease(MothershipHTTPRequest obj)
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

	// Token: 0x060030B1 RID: 12465 RVA: 0x0003FD9C File Offset: 0x0003DF9C
	~MothershipHTTPRequest()
	{
		this.Dispose(false);
	}

	// Token: 0x060030B2 RID: 12466 RVA: 0x0003FDCC File Offset: 0x0003DFCC
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060030B3 RID: 12467 RVA: 0x0003FDDC File Offset: 0x0003DFDC
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipHTTPRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700031C RID: 796
	// (get) Token: 0x060030B5 RID: 12469 RVA: 0x0003FE74 File Offset: 0x0003E074
	// (set) Token: 0x060030B4 RID: 12468 RVA: 0x0003FE54 File Offset: 0x0003E054
	public HeadersVector RequestHeaders
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipHTTPRequest_RequestHeaders_get(this.swigCPtr);
			HeadersVector result = (intPtr == IntPtr.Zero) ? null : new HeadersVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHTTPRequest_RequestHeaders_set(this.swigCPtr, HeadersVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700031D RID: 797
	// (get) Token: 0x060030B7 RID: 12471 RVA: 0x0003FECC File Offset: 0x0003E0CC
	// (set) Token: 0x060030B6 RID: 12470 RVA: 0x0003FEB1 File Offset: 0x0003E0B1
	public string Body
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipHTTPRequest_Body_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHTTPRequest_Body_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700031E RID: 798
	// (get) Token: 0x060030B9 RID: 12473 RVA: 0x0003FF01 File Offset: 0x0003E101
	// (set) Token: 0x060030B8 RID: 12472 RVA: 0x0003FEE6 File Offset: 0x0003E0E6
	public string Path
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipHTTPRequest_Path_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHTTPRequest_Path_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700031F RID: 799
	// (get) Token: 0x060030BB RID: 12475 RVA: 0x0003FF36 File Offset: 0x0003E136
	// (set) Token: 0x060030BA RID: 12474 RVA: 0x0003FF1B File Offset: 0x0003E11B
	public MothershipHTTPVerbs Verb
	{
		get
		{
			MothershipHTTPVerbs result = (MothershipHTTPVerbs)MothershipApiPINVOKE.MothershipHTTPRequest_Verb_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHTTPRequest_Verb_set(this.swigCPtr, (int)value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000320 RID: 800
	// (get) Token: 0x060030BD RID: 12477 RVA: 0x0003FF70 File Offset: 0x0003E170
	// (set) Token: 0x060030BC RID: 12476 RVA: 0x0003FF50 File Offset: 0x0003E150
	public SWIGTYPE_p_void cbData
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipHTTPRequest_cbData_get(this.swigCPtr);
			SWIGTYPE_p_void result = (intPtr == IntPtr.Zero) ? null : new SWIGTYPE_p_void(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHTTPRequest_cbData_set(this.swigCPtr, SWIGTYPE_p_void.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060030BE RID: 12478 RVA: 0x0003FFAD File Offset: 0x0003E1AD
	public MothershipHTTPRequest() : this(MothershipApiPINVOKE.new_MothershipHTTPRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003AD RID: 941
	private HandleRef swigCPtr;

	// Token: 0x040003AE RID: 942
	protected bool swigCMemOwn;
}
