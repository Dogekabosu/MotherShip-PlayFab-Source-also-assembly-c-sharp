using System;
using System.Runtime.InteropServices;

// Token: 0x020002A4 RID: 676
public class UpdateQuestError : MothershipError
{
	// Token: 0x06004142 RID: 16706 RVA: 0x0006AE2C File Offset: 0x0006902C
	internal UpdateQuestError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateQuestError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004143 RID: 16707 RVA: 0x0006AE48 File Offset: 0x00069048
	internal static HandleRef getCPtr(UpdateQuestError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004144 RID: 16708 RVA: 0x0006AE5F File Offset: 0x0006905F
	internal static HandleRef swigRelease(UpdateQuestError obj)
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

	// Token: 0x06004145 RID: 16709 RVA: 0x0006AE98 File Offset: 0x00069098
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateQuestError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004146 RID: 16710 RVA: 0x0006AF18 File Offset: 0x00069118
	public UpdateQuestError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_UpdateQuestError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004147 RID: 16711 RVA: 0x0006AF38 File Offset: 0x00069138
	public UpdateQuestError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_UpdateQuestError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004148 RID: 16712 RVA: 0x0006AF56 File Offset: 0x00069156
	public UpdateQuestError(string message, int statusCode) : this(MothershipApiPINVOKE.new_UpdateQuestError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005D8 RID: 1496
	private HandleRef swigCPtr;
}
