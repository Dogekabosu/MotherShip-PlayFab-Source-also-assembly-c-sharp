using System;
using System.Runtime.InteropServices;

// Token: 0x02000269 RID: 617
public class TitleResult : MothershipResponse
{
	// Token: 0x06003E3C RID: 15932 RVA: 0x0006216F File Offset: 0x0006036F
	internal TitleResult(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.TitleResult_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003E3D RID: 15933 RVA: 0x0006218B File Offset: 0x0006038B
	internal static HandleRef getCPtr(TitleResult obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003E3E RID: 15934 RVA: 0x000621A2 File Offset: 0x000603A2
	internal static HandleRef swigRelease(TitleResult obj)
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

	// Token: 0x06003E3F RID: 15935 RVA: 0x000621DC File Offset: 0x000603DC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_TitleResult(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003E40 RID: 15936 RVA: 0x0006225C File Offset: 0x0006045C
	public TitleResult() : this(MothershipApiPINVOKE.new_TitleResult__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E41 RID: 15937 RVA: 0x00062277 File Offset: 0x00060477
	public TitleResult(string titleId, string titleName) : this(MothershipApiPINVOKE.new_TitleResult__SWIG_1(titleId, titleName), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x17000586 RID: 1414
	// (get) Token: 0x06003E43 RID: 15939 RVA: 0x000622AF File Offset: 0x000604AF
	// (set) Token: 0x06003E42 RID: 15938 RVA: 0x00062294 File Offset: 0x00060494
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.TitleResult_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TitleResult_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000587 RID: 1415
	// (get) Token: 0x06003E45 RID: 15941 RVA: 0x000622E4 File Offset: 0x000604E4
	// (set) Token: 0x06003E44 RID: 15940 RVA: 0x000622C9 File Offset: 0x000604C9
	public string title_name
	{
		get
		{
			string result = MothershipApiPINVOKE.TitleResult_title_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TitleResult_title_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x04000563 RID: 1379
	private HandleRef swigCPtr;
}
