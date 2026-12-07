using System;
using System.Runtime.InteropServices;

// Token: 0x020001A9 RID: 425
public class MothershipOpenWebSocketEventArgs : IDisposable
{
	// Token: 0x06003154 RID: 12628 RVA: 0x0004153B File Offset: 0x0003F73B
	internal MothershipOpenWebSocketEventArgs(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003155 RID: 12629 RVA: 0x00041557 File Offset: 0x0003F757
	internal static HandleRef getCPtr(MothershipOpenWebSocketEventArgs obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003156 RID: 12630 RVA: 0x0004156E File Offset: 0x0003F76E
	internal static HandleRef swigRelease(MothershipOpenWebSocketEventArgs obj)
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

	// Token: 0x06003157 RID: 12631 RVA: 0x000415A8 File Offset: 0x0003F7A8
	~MothershipOpenWebSocketEventArgs()
	{
		this.Dispose(false);
	}

	// Token: 0x06003158 RID: 12632 RVA: 0x000415D8 File Offset: 0x0003F7D8
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003159 RID: 12633 RVA: 0x000415E8 File Offset: 0x0003F7E8
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipOpenWebSocketEventArgs(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700034E RID: 846
	// (get) Token: 0x0600315B RID: 12635 RVA: 0x00041680 File Offset: 0x0003F880
	// (set) Token: 0x0600315A RID: 12634 RVA: 0x00041660 File Offset: 0x0003F860
	public HeadersVector RequestHeaders
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipOpenWebSocketEventArgs_RequestHeaders_get(this.swigCPtr);
			HeadersVector result = (intPtr == IntPtr.Zero) ? null : new HeadersVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipOpenWebSocketEventArgs_RequestHeaders_set(this.swigCPtr, HeadersVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700034F RID: 847
	// (get) Token: 0x0600315D RID: 12637 RVA: 0x000416D8 File Offset: 0x0003F8D8
	// (set) Token: 0x0600315C RID: 12636 RVA: 0x000416BD File Offset: 0x0003F8BD
	public string Path
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipOpenWebSocketEventArgs_Path_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipOpenWebSocketEventArgs_Path_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000350 RID: 848
	// (get) Token: 0x0600315F RID: 12639 RVA: 0x0004170D File Offset: 0x0003F90D
	// (set) Token: 0x0600315E RID: 12638 RVA: 0x000416F2 File Offset: 0x0003F8F2
	public IntPtr userData
	{
		get
		{
			IntPtr result = MothershipApiPINVOKE.MothershipOpenWebSocketEventArgs_userData_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipOpenWebSocketEventArgs_userData_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000351 RID: 849
	// (get) Token: 0x06003161 RID: 12641 RVA: 0x00041748 File Offset: 0x0003F948
	// (set) Token: 0x06003160 RID: 12640 RVA: 0x00041727 File Offset: 0x0003F927
	public SWIGTYPE_p_void cbData
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipOpenWebSocketEventArgs_cbData_get(this.swigCPtr);
			SWIGTYPE_p_void result = (intPtr == IntPtr.Zero) ? null : new SWIGTYPE_p_void(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipOpenWebSocketEventArgs_cbData_set(this.swigCPtr, SWIGTYPE_p_void.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003162 RID: 12642 RVA: 0x00041785 File Offset: 0x0003F985
	public MothershipOpenWebSocketEventArgs() : this(MothershipApiPINVOKE.new_MothershipOpenWebSocketEventArgs(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003C9 RID: 969
	private HandleRef swigCPtr;

	// Token: 0x040003CA RID: 970
	protected bool swigCMemOwn;
}
