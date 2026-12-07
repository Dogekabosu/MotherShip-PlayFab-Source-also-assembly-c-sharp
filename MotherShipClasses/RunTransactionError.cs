using System;
using System.Runtime.InteropServices;

// Token: 0x02000212 RID: 530
public class RunTransactionError : MothershipError
{
	// Token: 0x06003977 RID: 14711 RVA: 0x00055898 File Offset: 0x00053A98
	internal RunTransactionError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RunTransactionError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003978 RID: 14712 RVA: 0x000558B4 File Offset: 0x00053AB4
	internal static HandleRef getCPtr(RunTransactionError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003979 RID: 14713 RVA: 0x000558CB File Offset: 0x00053ACB
	internal static HandleRef swigRelease(RunTransactionError obj)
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

	// Token: 0x0600397A RID: 14714 RVA: 0x00055904 File Offset: 0x00053B04
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RunTransactionError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600397B RID: 14715 RVA: 0x00055984 File Offset: 0x00053B84
	public RunTransactionError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_RunTransactionError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600397C RID: 14716 RVA: 0x000559A4 File Offset: 0x00053BA4
	public RunTransactionError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_RunTransactionError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600397D RID: 14717 RVA: 0x000559C2 File Offset: 0x00053BC2
	public RunTransactionError(string message, int statusCode) : this(MothershipApiPINVOKE.new_RunTransactionError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004C6 RID: 1222
	private HandleRef swigCPtr;
}
