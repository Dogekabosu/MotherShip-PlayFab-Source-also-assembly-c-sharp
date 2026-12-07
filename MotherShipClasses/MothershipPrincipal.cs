using System;
using System.Runtime.InteropServices;

// Token: 0x020001AC RID: 428
public class MothershipPrincipal : IDisposable
{
	// Token: 0x06003196 RID: 12694 RVA: 0x00041ECB File Offset: 0x000400CB
	internal MothershipPrincipal(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003197 RID: 12695 RVA: 0x00041EE7 File Offset: 0x000400E7
	internal static HandleRef getCPtr(MothershipPrincipal obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003198 RID: 12696 RVA: 0x00041EFE File Offset: 0x000400FE
	internal static HandleRef swigRelease(MothershipPrincipal obj)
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

	// Token: 0x06003199 RID: 12697 RVA: 0x00041F38 File Offset: 0x00040138
	~MothershipPrincipal()
	{
		this.Dispose(false);
	}

	// Token: 0x0600319A RID: 12698 RVA: 0x00041F68 File Offset: 0x00040168
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600319B RID: 12699 RVA: 0x00041F78 File Offset: 0x00040178
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipPrincipal(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600319C RID: 12700 RVA: 0x00041FF0 File Offset: 0x000401F0
	public MothershipPrincipal(MothershipPrincipal.Value v) : this(MothershipApiPINVOKE.new_MothershipPrincipal((int)v), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600319D RID: 12701 RVA: 0x0004200C File Offset: 0x0004020C
	public string toString()
	{
		string result = MothershipApiPINVOKE.MothershipPrincipal_toString(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600319E RID: 12702 RVA: 0x00042026 File Offset: 0x00040226
	public MothershipPrincipal.Value getValue()
	{
		MothershipPrincipal.Value result = (MothershipPrincipal.Value)MothershipApiPINVOKE.MothershipPrincipal_getValue(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x040003DD RID: 989
	private HandleRef swigCPtr;

	// Token: 0x040003DE RID: 990
	protected bool swigCMemOwn;

	// Token: 0x02000390 RID: 912
	public enum Value
	{
		// Token: 0x040006EF RID: 1775
		CLIENT,
		// Token: 0x040006F0 RID: 1776
		SERVER,
		// Token: 0x040006F1 RID: 1777
		AUTOMATION
	}
}
