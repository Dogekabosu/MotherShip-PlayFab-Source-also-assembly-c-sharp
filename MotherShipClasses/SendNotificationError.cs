using System;
using System.Runtime.InteropServices;

// Token: 0x02000214 RID: 532
public class SendNotificationError : MothershipError
{
	// Token: 0x06003987 RID: 14727 RVA: 0x00055C64 File Offset: 0x00053E64
	internal SendNotificationError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SendNotificationError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003988 RID: 14728 RVA: 0x00055C80 File Offset: 0x00053E80
	internal static HandleRef getCPtr(SendNotificationError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003989 RID: 14729 RVA: 0x00055C97 File Offset: 0x00053E97
	internal static HandleRef swigRelease(SendNotificationError obj)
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

	// Token: 0x0600398A RID: 14730 RVA: 0x00055CD0 File Offset: 0x00053ED0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SendNotificationError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600398B RID: 14731 RVA: 0x00055D50 File Offset: 0x00053F50
	public SendNotificationError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_SendNotificationError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600398C RID: 14732 RVA: 0x00055D70 File Offset: 0x00053F70
	public SendNotificationError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_SendNotificationError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600398D RID: 14733 RVA: 0x00055D8E File Offset: 0x00053F8E
	public SendNotificationError(string message, int statusCode) : this(MothershipApiPINVOKE.new_SendNotificationError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004CB RID: 1227
	private HandleRef swigCPtr;
}
