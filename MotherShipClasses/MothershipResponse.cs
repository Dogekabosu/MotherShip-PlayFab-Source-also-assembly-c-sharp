using System;
using System.Runtime.InteropServices;

// Token: 0x020001B9 RID: 441
public class MothershipResponse : IDisposable
{
	// Token: 0x06003274 RID: 12916 RVA: 0x00044008 File Offset: 0x00042208
	internal MothershipResponse(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003275 RID: 12917 RVA: 0x00044024 File Offset: 0x00042224
	internal static HandleRef getCPtr(MothershipResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003276 RID: 12918 RVA: 0x0004403B File Offset: 0x0004223B
	internal static HandleRef swigRelease(MothershipResponse obj)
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

	// Token: 0x06003277 RID: 12919 RVA: 0x00044074 File Offset: 0x00042274
	~MothershipResponse()
	{
		this.Dispose(false);
	}

	// Token: 0x06003278 RID: 12920 RVA: 0x000440A4 File Offset: 0x000422A4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003279 RID: 12921 RVA: 0x000440B4 File Offset: 0x000422B4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600327A RID: 12922 RVA: 0x0004412C File Offset: 0x0004232C
	public virtual bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000396 RID: 918
	// (get) Token: 0x0600327C RID: 12924 RVA: 0x00044162 File Offset: 0x00042362
	// (set) Token: 0x0600327B RID: 12923 RVA: 0x00044147 File Offset: 0x00042347
	public int statusCode
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipResponse_statusCode_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipResponse_statusCode_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600327D RID: 12925 RVA: 0x0004417C File Offset: 0x0004237C
	public MothershipResponse() : this(MothershipApiPINVOKE.new_MothershipResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003F3 RID: 1011
	private HandleRef swigCPtr;

	// Token: 0x040003F4 RID: 1012
	protected bool swigCMemOwn;
}
