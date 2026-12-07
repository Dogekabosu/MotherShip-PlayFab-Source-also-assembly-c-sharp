using System;
using System.Runtime.InteropServices;

// Token: 0x020001CB RID: 459
public class MothershipWebSocketMessage : IDisposable
{
	// Token: 0x060033F7 RID: 13303 RVA: 0x000476F5 File Offset: 0x000458F5
	internal MothershipWebSocketMessage(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060033F8 RID: 13304 RVA: 0x00047711 File Offset: 0x00045911
	internal static HandleRef getCPtr(MothershipWebSocketMessage obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060033F9 RID: 13305 RVA: 0x00047728 File Offset: 0x00045928
	internal static HandleRef swigRelease(MothershipWebSocketMessage obj)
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

	// Token: 0x060033FA RID: 13306 RVA: 0x00047760 File Offset: 0x00045960
	~MothershipWebSocketMessage()
	{
		this.Dispose(false);
	}

	// Token: 0x060033FB RID: 13307 RVA: 0x00047790 File Offset: 0x00045990
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060033FC RID: 13308 RVA: 0x000477A0 File Offset: 0x000459A0
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipWebSocketMessage(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x060033FD RID: 13309 RVA: 0x00047818 File Offset: 0x00045A18
	public virtual bool ParseFromMessageString(string message)
	{
		bool result = MothershipApiPINVOKE.MothershipWebSocketMessage_ParseFromMessageString(this.swigCPtr, message);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060033FE RID: 13310 RVA: 0x00047833 File Offset: 0x00045A33
	public MothershipWebSocketMessage() : this(MothershipApiPINVOKE.new_MothershipWebSocketMessage(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400041A RID: 1050
	private HandleRef swigCPtr;

	// Token: 0x0400041B RID: 1051
	protected bool swigCMemOwn;
}
