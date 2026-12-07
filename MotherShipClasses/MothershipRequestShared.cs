using System;
using System.Runtime.InteropServices;

// Token: 0x020001B8 RID: 440
public class MothershipRequestShared : MothershipRequest
{
	// Token: 0x06003270 RID: 12912 RVA: 0x00043F1B File Offset: 0x0004211B
	internal MothershipRequestShared(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipRequestShared_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003271 RID: 12913 RVA: 0x00043F37 File Offset: 0x00042137
	internal static HandleRef getCPtr(MothershipRequestShared obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003272 RID: 12914 RVA: 0x00043F4E File Offset: 0x0004214E
	internal static HandleRef swigRelease(MothershipRequestShared obj)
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

	// Token: 0x06003273 RID: 12915 RVA: 0x00043F88 File Offset: 0x00042188
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipRequestShared(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x040003F2 RID: 1010
	private HandleRef swigCPtr;
}
