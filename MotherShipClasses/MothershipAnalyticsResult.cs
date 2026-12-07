using System;
using System.Runtime.InteropServices;

// Token: 0x02000185 RID: 389
public class MothershipAnalyticsResult : IDisposable
{
	// Token: 0x060012CB RID: 4811 RVA: 0x00039BA8 File Offset: 0x00037DA8
	internal MothershipAnalyticsResult(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060012CC RID: 4812 RVA: 0x00039BC4 File Offset: 0x00037DC4
	internal static HandleRef getCPtr(MothershipAnalyticsResult obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060012CD RID: 4813 RVA: 0x00039BDB File Offset: 0x00037DDB
	internal static HandleRef swigRelease(MothershipAnalyticsResult obj)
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

	// Token: 0x060012CE RID: 4814 RVA: 0x00039C14 File Offset: 0x00037E14
	~MothershipAnalyticsResult()
	{
		this.Dispose(false);
	}

	// Token: 0x060012CF RID: 4815 RVA: 0x00039C44 File Offset: 0x00037E44
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060012D0 RID: 4816 RVA: 0x00039C54 File Offset: 0x00037E54
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipAnalyticsResult(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170002B0 RID: 688
	// (get) Token: 0x060012D2 RID: 4818 RVA: 0x00039CEC File Offset: 0x00037EEC
	// (set) Token: 0x060012D1 RID: 4817 RVA: 0x00039CCC File Offset: 0x00037ECC
	public AnalyticsResponseVector results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipAnalyticsResult_results_get(this.swigCPtr);
			AnalyticsResponseVector result = (intPtr == IntPtr.Zero) ? null : new AnalyticsResponseVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAnalyticsResult_results_set(this.swigCPtr, AnalyticsResponseVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060012D3 RID: 4819 RVA: 0x00039D29 File Offset: 0x00037F29
	public bool ParseFromString(string string_)
	{
		bool result = MothershipApiPINVOKE.MothershipAnalyticsResult_ParseFromString(this.swigCPtr, string_);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060012D4 RID: 4820 RVA: 0x00039D44 File Offset: 0x00037F44
	public MothershipAnalyticsResult() : this(MothershipApiPINVOKE.new_MothershipAnalyticsResult(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000387 RID: 903
	private HandleRef swigCPtr;

	// Token: 0x04000388 RID: 904
	protected bool swigCMemOwn;
}
