using System;
using System.Runtime.InteropServices;

// Token: 0x020001BE RID: 446
public class MothershipServerKey : IDisposable
{
	// Token: 0x06003302 RID: 13058 RVA: 0x00045516 File Offset: 0x00043716
	internal MothershipServerKey(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003303 RID: 13059 RVA: 0x00045532 File Offset: 0x00043732
	internal static HandleRef getCPtr(MothershipServerKey obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003304 RID: 13060 RVA: 0x00045549 File Offset: 0x00043749
	internal static HandleRef swigRelease(MothershipServerKey obj)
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

	// Token: 0x06003305 RID: 13061 RVA: 0x00045580 File Offset: 0x00043780
	~MothershipServerKey()
	{
		this.Dispose(false);
	}

	// Token: 0x06003306 RID: 13062 RVA: 0x000455B0 File Offset: 0x000437B0
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003307 RID: 13063 RVA: 0x000455C0 File Offset: 0x000437C0
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipServerKey(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700039E RID: 926
	// (get) Token: 0x06003309 RID: 13065 RVA: 0x00045653 File Offset: 0x00043853
	// (set) Token: 0x06003308 RID: 13064 RVA: 0x00045638 File Offset: 0x00043838
	public string key_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipServerKey_key_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipServerKey_key_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700039F RID: 927
	// (get) Token: 0x0600330B RID: 13067 RVA: 0x00045688 File Offset: 0x00043888
	// (set) Token: 0x0600330A RID: 13066 RVA: 0x0004566D File Offset: 0x0004386D
	public string key_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipServerKey_key_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipServerKey_key_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003A0 RID: 928
	// (get) Token: 0x0600330D RID: 13069 RVA: 0x000456BD File Offset: 0x000438BD
	// (set) Token: 0x0600330C RID: 13068 RVA: 0x000456A2 File Offset: 0x000438A2
	public string secret
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipServerKey_secret_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipServerKey_secret_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600330E RID: 13070 RVA: 0x000456D7 File Offset: 0x000438D7
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipServerKey_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600330F RID: 13071 RVA: 0x000456F2 File Offset: 0x000438F2
	public MothershipServerKey() : this(MothershipApiPINVOKE.new_MothershipServerKey(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003FD RID: 1021
	private HandleRef swigCPtr;

	// Token: 0x040003FE RID: 1022
	protected bool swigCMemOwn;
}
