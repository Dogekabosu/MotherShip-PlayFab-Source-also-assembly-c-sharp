using System;
using System.Runtime.InteropServices;

// Token: 0x0200002A RID: 42
public class ClientAuthenticationFailedError : MothershipError
{
	// Token: 0x06000259 RID: 601 RVA: 0x000088E0 File Offset: 0x00006AE0
	internal ClientAuthenticationFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ClientAuthenticationFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600025A RID: 602 RVA: 0x000088FC File Offset: 0x00006AFC
	internal static HandleRef getCPtr(ClientAuthenticationFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600025B RID: 603 RVA: 0x00008913 File Offset: 0x00006B13
	internal static HandleRef swigRelease(ClientAuthenticationFailedError obj)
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

	// Token: 0x0600025C RID: 604 RVA: 0x0000894C File Offset: 0x00006B4C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ClientAuthenticationFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600025D RID: 605 RVA: 0x000089CC File Offset: 0x00006BCC
	public ClientAuthenticationFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_ClientAuthenticationFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600025E RID: 606 RVA: 0x000089EC File Offset: 0x00006BEC
	public ClientAuthenticationFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_ClientAuthenticationFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600025F RID: 607 RVA: 0x00008A0A File Offset: 0x00006C0A
	public ClientAuthenticationFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_ClientAuthenticationFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400005F RID: 95
	private HandleRef swigCPtr;
}
