using System;
using System.Runtime.InteropServices;

// Token: 0x0200018F RID: 399
public class MothershipCloseWebSocketEventArgs : IDisposable
{
	// Token: 0x06002FD2 RID: 12242 RVA: 0x0003DC27 File Offset: 0x0003BE27
	internal MothershipCloseWebSocketEventArgs(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06002FD3 RID: 12243 RVA: 0x0003DC43 File Offset: 0x0003BE43
	internal static HandleRef getCPtr(MothershipCloseWebSocketEventArgs obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06002FD4 RID: 12244 RVA: 0x0003DC5A File Offset: 0x0003BE5A
	internal static HandleRef swigRelease(MothershipCloseWebSocketEventArgs obj)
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

	// Token: 0x06002FD5 RID: 12245 RVA: 0x0003DC94 File Offset: 0x0003BE94
	~MothershipCloseWebSocketEventArgs()
	{
		this.Dispose(false);
	}

	// Token: 0x06002FD6 RID: 12246 RVA: 0x0003DCC4 File Offset: 0x0003BEC4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06002FD7 RID: 12247 RVA: 0x0003DCD4 File Offset: 0x0003BED4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipCloseWebSocketEventArgs(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x06002FD9 RID: 12249 RVA: 0x0003DD67 File Offset: 0x0003BF67
	// (set) Token: 0x06002FD8 RID: 12248 RVA: 0x0003DD4C File Offset: 0x0003BF4C
	public string Path
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipCloseWebSocketEventArgs_Path_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipCloseWebSocketEventArgs_Path_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002E9 RID: 745
	// (get) Token: 0x06002FDB RID: 12251 RVA: 0x0003DD9C File Offset: 0x0003BF9C
	// (set) Token: 0x06002FDA RID: 12250 RVA: 0x0003DD81 File Offset: 0x0003BF81
	public IntPtr userData
	{
		get
		{
			IntPtr result = MothershipApiPINVOKE.MothershipCloseWebSocketEventArgs_userData_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipCloseWebSocketEventArgs_userData_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002EA RID: 746
	// (get) Token: 0x06002FDD RID: 12253 RVA: 0x0003DDD8 File Offset: 0x0003BFD8
	// (set) Token: 0x06002FDC RID: 12252 RVA: 0x0003DDB6 File Offset: 0x0003BFB6
	public SWIGTYPE_p_void cbData
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipCloseWebSocketEventArgs_cbData_get(this.swigCPtr);
			SWIGTYPE_p_void result = (intPtr == IntPtr.Zero) ? null : new SWIGTYPE_p_void(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipCloseWebSocketEventArgs_cbData_set(this.swigCPtr, SWIGTYPE_p_void.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06002FDE RID: 12254 RVA: 0x0003DE15 File Offset: 0x0003C015
	public MothershipCloseWebSocketEventArgs() : this(MothershipApiPINVOKE.new_MothershipCloseWebSocketEventArgs(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000397 RID: 919
	private HandleRef swigCPtr;

	// Token: 0x04000398 RID: 920
	protected bool swigCMemOwn;
}
