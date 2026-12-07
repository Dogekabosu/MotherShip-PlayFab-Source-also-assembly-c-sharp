using System;
using System.Runtime.InteropServices;

// Token: 0x020001A0 RID: 416
public class MothershipHTTPResponse : IDisposable
{
	// Token: 0x060030BF RID: 12479 RVA: 0x0003FFC8 File Offset: 0x0003E1C8
	internal MothershipHTTPResponse(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060030C0 RID: 12480 RVA: 0x0003FFE4 File Offset: 0x0003E1E4
	internal static HandleRef getCPtr(MothershipHTTPResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060030C1 RID: 12481 RVA: 0x0003FFFB File Offset: 0x0003E1FB
	internal static HandleRef swigRelease(MothershipHTTPResponse obj)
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

	// Token: 0x060030C2 RID: 12482 RVA: 0x00040034 File Offset: 0x0003E234
	~MothershipHTTPResponse()
	{
		this.Dispose(false);
	}

	// Token: 0x060030C3 RID: 12483 RVA: 0x00040064 File Offset: 0x0003E264
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060030C4 RID: 12484 RVA: 0x00040074 File Offset: 0x0003E274
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipHTTPResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000321 RID: 801
	// (get) Token: 0x060030C6 RID: 12486 RVA: 0x0004010C File Offset: 0x0003E30C
	// (set) Token: 0x060030C5 RID: 12485 RVA: 0x000400EC File Offset: 0x0003E2EC
	public HeadersVector ResponseHeaders
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipHTTPResponse_ResponseHeaders_get(this.swigCPtr);
			HeadersVector result = (intPtr == IntPtr.Zero) ? null : new HeadersVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHTTPResponse_ResponseHeaders_set(this.swigCPtr, HeadersVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000322 RID: 802
	// (get) Token: 0x060030C8 RID: 12488 RVA: 0x00040164 File Offset: 0x0003E364
	// (set) Token: 0x060030C7 RID: 12487 RVA: 0x00040149 File Offset: 0x0003E349
	public string Body
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipHTTPResponse_Body_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHTTPResponse_Body_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000323 RID: 803
	// (get) Token: 0x060030CA RID: 12490 RVA: 0x00040199 File Offset: 0x0003E399
	// (set) Token: 0x060030C9 RID: 12489 RVA: 0x0004017E File Offset: 0x0003E37E
	public string Url
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipHTTPResponse_Url_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHTTPResponse_Url_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000324 RID: 804
	// (get) Token: 0x060030CC RID: 12492 RVA: 0x000401CE File Offset: 0x0003E3CE
	// (set) Token: 0x060030CB RID: 12491 RVA: 0x000401B3 File Offset: 0x0003E3B3
	public MothershipHTTPVerbs Verb
	{
		get
		{
			MothershipHTTPVerbs result = (MothershipHTTPVerbs)MothershipApiPINVOKE.MothershipHTTPResponse_Verb_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHTTPResponse_Verb_set(this.swigCPtr, (int)value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000325 RID: 805
	// (get) Token: 0x060030CE RID: 12494 RVA: 0x00040203 File Offset: 0x0003E403
	// (set) Token: 0x060030CD RID: 12493 RVA: 0x000401E8 File Offset: 0x0003E3E8
	public int statusCode
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipHTTPResponse_statusCode_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHTTPResponse_statusCode_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000326 RID: 806
	// (get) Token: 0x060030D0 RID: 12496 RVA: 0x00040240 File Offset: 0x0003E440
	// (set) Token: 0x060030CF RID: 12495 RVA: 0x0004021D File Offset: 0x0003E41D
	public SWIGTYPE_p_void cbData
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipHTTPResponse_cbData_get(this.swigCPtr);
			SWIGTYPE_p_void result = (intPtr == IntPtr.Zero) ? null : new SWIGTYPE_p_void(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHTTPResponse_cbData_set(this.swigCPtr, SWIGTYPE_p_void.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060030D1 RID: 12497 RVA: 0x0004027D File Offset: 0x0003E47D
	public MothershipHTTPResponse() : this(MothershipApiPINVOKE.new_MothershipHTTPResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003AF RID: 943
	private HandleRef swigCPtr;

	// Token: 0x040003B0 RID: 944
	protected bool swigCMemOwn;
}
