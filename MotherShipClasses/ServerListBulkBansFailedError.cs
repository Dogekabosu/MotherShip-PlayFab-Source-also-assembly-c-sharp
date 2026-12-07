using System;
using System.Runtime.InteropServices;

// Token: 0x02000225 RID: 549
public class ServerListBulkBansFailedError : MothershipError
{
	// Token: 0x06003A35 RID: 14901 RVA: 0x00057E45 File Offset: 0x00056045
	internal ServerListBulkBansFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerListBulkBansFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A36 RID: 14902 RVA: 0x00057E61 File Offset: 0x00056061
	internal static HandleRef getCPtr(ServerListBulkBansFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A37 RID: 14903 RVA: 0x00057E78 File Offset: 0x00056078
	internal static HandleRef swigRelease(ServerListBulkBansFailedError obj)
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

	// Token: 0x06003A38 RID: 14904 RVA: 0x00057EB0 File Offset: 0x000560B0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerListBulkBansFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003A39 RID: 14905 RVA: 0x00057F30 File Offset: 0x00056130
	public ServerListBulkBansFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_ServerListBulkBansFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003A3A RID: 14906 RVA: 0x00057F50 File Offset: 0x00056150
	public ServerListBulkBansFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_ServerListBulkBansFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003A3B RID: 14907 RVA: 0x00057F6E File Offset: 0x0005616E
	public ServerListBulkBansFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_ServerListBulkBansFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004EB RID: 1259
	private HandleRef swigCPtr;
}
