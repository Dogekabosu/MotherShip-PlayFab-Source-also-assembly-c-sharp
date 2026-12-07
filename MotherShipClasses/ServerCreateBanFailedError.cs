using System;
using System.Runtime.InteropServices;

// Token: 0x0200021B RID: 539
public class ServerCreateBanFailedError : MothershipError
{
	// Token: 0x060039C8 RID: 14792 RVA: 0x000569A8 File Offset: 0x00054BA8
	internal ServerCreateBanFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerCreateBanFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060039C9 RID: 14793 RVA: 0x000569C4 File Offset: 0x00054BC4
	internal static HandleRef getCPtr(ServerCreateBanFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060039CA RID: 14794 RVA: 0x000569DB File Offset: 0x00054BDB
	internal static HandleRef swigRelease(ServerCreateBanFailedError obj)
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

	// Token: 0x060039CB RID: 14795 RVA: 0x00056A14 File Offset: 0x00054C14
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerCreateBanFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060039CC RID: 14796 RVA: 0x00056A94 File Offset: 0x00054C94
	public ServerCreateBanFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_ServerCreateBanFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060039CD RID: 14797 RVA: 0x00056AB4 File Offset: 0x00054CB4
	public ServerCreateBanFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_ServerCreateBanFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060039CE RID: 14798 RVA: 0x00056AD2 File Offset: 0x00054CD2
	public ServerCreateBanFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_ServerCreateBanFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004D8 RID: 1240
	private HandleRef swigCPtr;
}
