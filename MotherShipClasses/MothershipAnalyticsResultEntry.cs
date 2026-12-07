using System;
using System.Runtime.InteropServices;

// Token: 0x02000186 RID: 390
public class MothershipAnalyticsResultEntry : IDisposable
{
	// Token: 0x060012D5 RID: 4821 RVA: 0x00039D5F File Offset: 0x00037F5F
	internal MothershipAnalyticsResultEntry(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060012D6 RID: 4822 RVA: 0x00039D7B File Offset: 0x00037F7B
	internal static HandleRef getCPtr(MothershipAnalyticsResultEntry obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060012D7 RID: 4823 RVA: 0x00039D92 File Offset: 0x00037F92
	internal static HandleRef swigRelease(MothershipAnalyticsResultEntry obj)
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

	// Token: 0x060012D8 RID: 4824 RVA: 0x00039DCC File Offset: 0x00037FCC
	~MothershipAnalyticsResultEntry()
	{
		this.Dispose(false);
	}

	// Token: 0x060012D9 RID: 4825 RVA: 0x00039DFC File Offset: 0x00037FFC
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060012DA RID: 4826 RVA: 0x00039E0C File Offset: 0x0003800C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipAnalyticsResultEntry(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170002B1 RID: 689
	// (get) Token: 0x060012DC RID: 4828 RVA: 0x00039E9F File Offset: 0x0003809F
	// (set) Token: 0x060012DB RID: 4827 RVA: 0x00039E84 File Offset: 0x00038084
	public string event_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAnalyticsResultEntry_event_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAnalyticsResultEntry_event_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002B2 RID: 690
	// (get) Token: 0x060012DE RID: 4830 RVA: 0x00039ED4 File Offset: 0x000380D4
	// (set) Token: 0x060012DD RID: 4829 RVA: 0x00039EB9 File Offset: 0x000380B9
	public int error_code
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipAnalyticsResultEntry_error_code_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAnalyticsResultEntry_error_code_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002B3 RID: 691
	// (get) Token: 0x060012E0 RID: 4832 RVA: 0x00039F09 File Offset: 0x00038109
	// (set) Token: 0x060012DF RID: 4831 RVA: 0x00039EEE File Offset: 0x000380EE
	public string error_message
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAnalyticsResultEntry_error_message_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAnalyticsResultEntry_error_message_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060012E1 RID: 4833 RVA: 0x00039F23 File Offset: 0x00038123
	public MothershipAnalyticsResultEntry() : this(MothershipApiPINVOKE.new_MothershipAnalyticsResultEntry(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000389 RID: 905
	private HandleRef swigCPtr;

	// Token: 0x0400038A RID: 906
	protected bool swigCMemOwn;
}
