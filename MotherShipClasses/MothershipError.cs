using System;
using System.Runtime.InteropServices;

// Token: 0x02000195 RID: 405
public class MothershipError : IDisposable
{
	// Token: 0x0600303B RID: 12347 RVA: 0x0003EAAC File Offset: 0x0003CCAC
	internal MothershipError(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600303C RID: 12348 RVA: 0x0003EAC8 File Offset: 0x0003CCC8
	internal static HandleRef getCPtr(MothershipError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600303D RID: 12349 RVA: 0x0003EADF File Offset: 0x0003CCDF
	internal static HandleRef swigRelease(MothershipError obj)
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

	// Token: 0x0600303E RID: 12350 RVA: 0x0003EB18 File Offset: 0x0003CD18
	~MothershipError()
	{
		this.Dispose(false);
	}

	// Token: 0x0600303F RID: 12351 RVA: 0x0003EB48 File Offset: 0x0003CD48
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003040 RID: 12352 RVA: 0x0003EB58 File Offset: 0x0003CD58
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000306 RID: 774
	// (get) Token: 0x06003042 RID: 12354 RVA: 0x0003EBEB File Offset: 0x0003CDEB
	// (set) Token: 0x06003041 RID: 12353 RVA: 0x0003EBD0 File Offset: 0x0003CDD0
	public string Name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipError_Name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipError_Name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000307 RID: 775
	// (get) Token: 0x06003044 RID: 12356 RVA: 0x0003EC20 File Offset: 0x0003CE20
	// (set) Token: 0x06003043 RID: 12355 RVA: 0x0003EC05 File Offset: 0x0003CE05
	public string Message
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipError_Message_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipError_Message_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000308 RID: 776
	// (get) Token: 0x06003046 RID: 12358 RVA: 0x0003EC55 File Offset: 0x0003CE55
	// (set) Token: 0x06003045 RID: 12357 RVA: 0x0003EC3A File Offset: 0x0003CE3A
	public string TraceId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipError_TraceId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipError_TraceId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000309 RID: 777
	// (get) Token: 0x06003048 RID: 12360 RVA: 0x0003EC8A File Offset: 0x0003CE8A
	// (set) Token: 0x06003047 RID: 12359 RVA: 0x0003EC6F File Offset: 0x0003CE6F
	public string MothershipErrorCode
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipError_MothershipErrorCode_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipError_MothershipErrorCode_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700030A RID: 778
	// (get) Token: 0x0600304A RID: 12362 RVA: 0x0003ECBF File Offset: 0x0003CEBF
	// (set) Token: 0x06003049 RID: 12361 RVA: 0x0003ECA4 File Offset: 0x0003CEA4
	public int StatusCode
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipError_StatusCode_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipError_StatusCode_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600304B RID: 12363 RVA: 0x0003ECD9 File Offset: 0x0003CED9
	public MothershipError(string name, string message, string traceId, string mothershipErrorCode, int statusCode) : this(MothershipApiPINVOKE.new_MothershipError__SWIG_0(name, message, traceId, mothershipErrorCode, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600304C RID: 12364 RVA: 0x0003ECFB File Offset: 0x0003CEFB
	public MothershipError(string name, string message, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_MothershipError__SWIG_1(name, message, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600304D RID: 12365 RVA: 0x0003ED1B File Offset: 0x0003CF1B
	public MothershipError(string name, string message, string traceId) : this(MothershipApiPINVOKE.new_MothershipError__SWIG_2(name, message, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600304E RID: 12366 RVA: 0x0003ED39 File Offset: 0x0003CF39
	public MothershipError(string name, string message) : this(MothershipApiPINVOKE.new_MothershipError__SWIG_3(name, message), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600304F RID: 12367 RVA: 0x0003ED56 File Offset: 0x0003CF56
	public MothershipError(string name) : this(MothershipApiPINVOKE.new_MothershipError__SWIG_4(name), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003050 RID: 12368 RVA: 0x0003ED72 File Offset: 0x0003CF72
	public MothershipError() : this(MothershipApiPINVOKE.new_MothershipError__SWIG_5(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003A1 RID: 929
	private HandleRef swigCPtr;

	// Token: 0x040003A2 RID: 930
	protected bool swigCMemOwn;
}
