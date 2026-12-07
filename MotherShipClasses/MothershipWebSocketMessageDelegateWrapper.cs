using System;
using System.Runtime.InteropServices;

// Token: 0x020001CC RID: 460
public class MothershipWebSocketMessageDelegateWrapper : IDisposable
{
	// Token: 0x060033FF RID: 13311 RVA: 0x0004784E File Offset: 0x00045A4E
	internal MothershipWebSocketMessageDelegateWrapper(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003400 RID: 13312 RVA: 0x0004786A File Offset: 0x00045A6A
	internal static HandleRef getCPtr(MothershipWebSocketMessageDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003401 RID: 13313 RVA: 0x00047881 File Offset: 0x00045A81
	internal static HandleRef swigRelease(MothershipWebSocketMessageDelegateWrapper obj)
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

	// Token: 0x06003402 RID: 13314 RVA: 0x000478B8 File Offset: 0x00045AB8
	~MothershipWebSocketMessageDelegateWrapper()
	{
		this.Dispose(false);
	}

	// Token: 0x06003403 RID: 13315 RVA: 0x000478E8 File Offset: 0x00045AE8
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003404 RID: 13316 RVA: 0x000478F8 File Offset: 0x00045AF8
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipWebSocketMessageDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003405 RID: 13317 RVA: 0x00047970 File Offset: 0x00045B70
	public virtual void OnOpenCallback(IntPtr userData)
	{
		MothershipApiPINVOKE.MothershipWebSocketMessageDelegateWrapper_OnOpenCallback(this.swigCPtr, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003406 RID: 13318 RVA: 0x0004798B File Offset: 0x00045B8B
	public virtual void OnMessageCallback(MothershipWebSocketMessage message, IntPtr userData)
	{
		MothershipApiPINVOKE.MothershipWebSocketMessageDelegateWrapper_OnMessageCallback(this.swigCPtr, MothershipWebSocketMessage.getCPtr(message), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003407 RID: 13319 RVA: 0x000479AC File Offset: 0x00045BAC
	public virtual void OnCloseCallback(IntPtr userData)
	{
		MothershipApiPINVOKE.MothershipWebSocketMessageDelegateWrapper_OnCloseCallback(this.swigCPtr, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003408 RID: 13320 RVA: 0x000479C7 File Offset: 0x00045BC7
	public virtual void OnErrorCallback(IntPtr userData)
	{
		MothershipApiPINVOKE.MothershipWebSocketMessageDelegateWrapper_OnErrorCallback(this.swigCPtr, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400041C RID: 1052
	private HandleRef swigCPtr;

	// Token: 0x0400041D RID: 1053
	protected bool swigCMemOwn;
}
