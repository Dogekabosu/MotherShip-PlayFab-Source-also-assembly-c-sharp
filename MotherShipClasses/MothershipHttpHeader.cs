using System;
using System.Runtime.InteropServices;

// Token: 0x0200019E RID: 414
public class MothershipHttpHeader : IDisposable
{
	// Token: 0x060030A3 RID: 12451 RVA: 0x0003FB88 File Offset: 0x0003DD88
	internal MothershipHttpHeader(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060030A4 RID: 12452 RVA: 0x0003FBA4 File Offset: 0x0003DDA4
	internal static HandleRef getCPtr(MothershipHttpHeader obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060030A5 RID: 12453 RVA: 0x0003FBBB File Offset: 0x0003DDBB
	internal static HandleRef swigRelease(MothershipHttpHeader obj)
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

	// Token: 0x060030A6 RID: 12454 RVA: 0x0003FBF4 File Offset: 0x0003DDF4
	~MothershipHttpHeader()
	{
		this.Dispose(false);
	}

	// Token: 0x060030A7 RID: 12455 RVA: 0x0003FC24 File Offset: 0x0003DE24
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060030A8 RID: 12456 RVA: 0x0003FC34 File Offset: 0x0003DE34
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipHttpHeader(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700031A RID: 794
	// (get) Token: 0x060030AA RID: 12458 RVA: 0x0003FCC7 File Offset: 0x0003DEC7
	// (set) Token: 0x060030A9 RID: 12457 RVA: 0x0003FCAC File Offset: 0x0003DEAC
	public string Name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipHttpHeader_Name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHttpHeader_Name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700031B RID: 795
	// (get) Token: 0x060030AC RID: 12460 RVA: 0x0003FCFC File Offset: 0x0003DEFC
	// (set) Token: 0x060030AB RID: 12459 RVA: 0x0003FCE1 File Offset: 0x0003DEE1
	public string Value
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipHttpHeader_Value_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipHttpHeader_Value_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060030AD RID: 12461 RVA: 0x0003FD16 File Offset: 0x0003DF16
	public MothershipHttpHeader() : this(MothershipApiPINVOKE.new_MothershipHttpHeader(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003AB RID: 939
	private HandleRef swigCPtr;

	// Token: 0x040003AC RID: 940
	protected bool swigCMemOwn;
}
