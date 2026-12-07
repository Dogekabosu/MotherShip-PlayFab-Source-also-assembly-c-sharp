using System;
using System.Runtime.InteropServices;

// Token: 0x020001B6 RID: 438
public class MothershipRequestCompleteDelegateWrapper : IDisposable
{
	// Token: 0x0600324A RID: 12874 RVA: 0x00043A16 File Offset: 0x00041C16
	internal MothershipRequestCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600324B RID: 12875 RVA: 0x00043A32 File Offset: 0x00041C32
	internal static HandleRef getCPtr(MothershipRequestCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600324C RID: 12876 RVA: 0x00043A49 File Offset: 0x00041C49
	internal static HandleRef swigRelease(MothershipRequestCompleteDelegateWrapper obj)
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

	// Token: 0x0600324D RID: 12877 RVA: 0x00043A80 File Offset: 0x00041C80
	~MothershipRequestCompleteDelegateWrapper()
	{
		this.Dispose(false);
	}

	// Token: 0x0600324E RID: 12878 RVA: 0x00043AB0 File Offset: 0x00041CB0
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600324F RID: 12879 RVA: 0x00043AC0 File Offset: 0x00041CC0
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipRequestCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003250 RID: 12880 RVA: 0x00043B38 File Offset: 0x00041D38
	public virtual void OnCompleteCallback(MothershipResponse response, bool wasSuccess, MothershipError error, IntPtr userData)
	{
		MothershipApiPINVOKE.MothershipRequestCompleteDelegateWrapper_OnCompleteCallback(this.swigCPtr, MothershipResponse.getCPtr(response), wasSuccess, MothershipError.getCPtr(error), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003EE RID: 1006
	private HandleRef swigCPtr;

	// Token: 0x040003EF RID: 1007
	protected bool swigCMemOwn;
}
