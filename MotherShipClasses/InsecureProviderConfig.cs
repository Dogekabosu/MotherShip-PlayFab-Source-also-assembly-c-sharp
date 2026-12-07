using System;
using System.Runtime.InteropServices;

// Token: 0x02000114 RID: 276
public class InsecureProviderConfig : IDisposable
{
	// Token: 0x06000C9E RID: 3230 RVA: 0x000283CC File Offset: 0x000265CC
	internal InsecureProviderConfig(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000C9F RID: 3231 RVA: 0x000283E8 File Offset: 0x000265E8
	internal static HandleRef getCPtr(InsecureProviderConfig obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000CA0 RID: 3232 RVA: 0x000283FF File Offset: 0x000265FF
	internal static HandleRef swigRelease(InsecureProviderConfig obj)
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

	// Token: 0x06000CA1 RID: 3233 RVA: 0x00028438 File Offset: 0x00026638
	~InsecureProviderConfig()
	{
		this.Dispose(false);
	}

	// Token: 0x06000CA2 RID: 3234 RVA: 0x00028468 File Offset: 0x00026668
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000CA3 RID: 3235 RVA: 0x00028478 File Offset: 0x00026678
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_InsecureProviderConfig(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170001BF RID: 447
	// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x0002850B File Offset: 0x0002670B
	// (set) Token: 0x06000CA4 RID: 3236 RVA: 0x000284F0 File Offset: 0x000266F0
	public bool isSet
	{
		get
		{
			bool result = MothershipApiPINVOKE.InsecureProviderConfig_isSet_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.InsecureProviderConfig_isSet_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001C0 RID: 448
	// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x00028540 File Offset: 0x00026740
	// (set) Token: 0x06000CA6 RID: 3238 RVA: 0x00028525 File Offset: 0x00026725
	public bool enabled
	{
		get
		{
			bool result = MothershipApiPINVOKE.InsecureProviderConfig_enabled_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.InsecureProviderConfig_enabled_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000CA8 RID: 3240 RVA: 0x0002855A File Offset: 0x0002675A
	public InsecureProviderConfig() : this(MothershipApiPINVOKE.new_InsecureProviderConfig(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000285 RID: 645
	private HandleRef swigCPtr;

	// Token: 0x04000286 RID: 646
	protected bool swigCMemOwn;
}
