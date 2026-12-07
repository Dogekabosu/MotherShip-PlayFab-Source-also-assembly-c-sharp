using System;
using System.Runtime.InteropServices;

// Token: 0x02000118 RID: 280
public class LevelDefinition : IDisposable
{
	// Token: 0x06000D26 RID: 3366 RVA: 0x000297CF File Offset: 0x000279CF
	internal LevelDefinition(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000D27 RID: 3367 RVA: 0x000297EB File Offset: 0x000279EB
	internal static HandleRef getCPtr(LevelDefinition obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000D28 RID: 3368 RVA: 0x00029802 File Offset: 0x00027A02
	internal static HandleRef swigRelease(LevelDefinition obj)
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

	// Token: 0x06000D29 RID: 3369 RVA: 0x0002983C File Offset: 0x00027A3C
	~LevelDefinition()
	{
		this.Dispose(false);
	}

	// Token: 0x06000D2A RID: 3370 RVA: 0x0002986C File Offset: 0x00027A6C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000D2B RID: 3371 RVA: 0x0002987C File Offset: 0x00027A7C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LevelDefinition(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170001D7 RID: 471
	// (get) Token: 0x06000D2D RID: 3373 RVA: 0x0002990F File Offset: 0x00027B0F
	// (set) Token: 0x06000D2C RID: 3372 RVA: 0x000298F4 File Offset: 0x00027AF4
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.LevelDefinition_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LevelDefinition_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001D8 RID: 472
	// (get) Token: 0x06000D2F RID: 3375 RVA: 0x00029944 File Offset: 0x00027B44
	// (set) Token: 0x06000D2E RID: 3374 RVA: 0x00029929 File Offset: 0x00027B29
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.LevelDefinition_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LevelDefinition_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001D9 RID: 473
	// (get) Token: 0x06000D31 RID: 3377 RVA: 0x00029979 File Offset: 0x00027B79
	// (set) Token: 0x06000D30 RID: 3376 RVA: 0x0002995E File Offset: 0x00027B5E
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.LevelDefinition_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LevelDefinition_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001DA RID: 474
	// (get) Token: 0x06000D33 RID: 3379 RVA: 0x000299AE File Offset: 0x00027BAE
	// (set) Token: 0x06000D32 RID: 3378 RVA: 0x00029993 File Offset: 0x00027B93
	public string track_id
	{
		get
		{
			string result = MothershipApiPINVOKE.LevelDefinition_track_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LevelDefinition_track_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001DB RID: 475
	// (get) Token: 0x06000D35 RID: 3381 RVA: 0x000299E3 File Offset: 0x00027BE3
	// (set) Token: 0x06000D34 RID: 3380 RVA: 0x000299C8 File Offset: 0x00027BC8
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.LevelDefinition_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LevelDefinition_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001DC RID: 476
	// (get) Token: 0x06000D37 RID: 3383 RVA: 0x00029A18 File Offset: 0x00027C18
	// (set) Token: 0x06000D36 RID: 3382 RVA: 0x000299FD File Offset: 0x00027BFD
	public int progression_amount
	{
		get
		{
			int result = MothershipApiPINVOKE.LevelDefinition_progression_amount_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LevelDefinition_progression_amount_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000D38 RID: 3384 RVA: 0x00029A32 File Offset: 0x00027C32
	public bool ParseFromString(string string_)
	{
		bool result = MothershipApiPINVOKE.LevelDefinition_ParseFromString(this.swigCPtr, string_);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000D39 RID: 3385 RVA: 0x00029A4D File Offset: 0x00027C4D
	public LevelDefinition() : this(MothershipApiPINVOKE.new_LevelDefinition(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000295 RID: 661
	private HandleRef swigCPtr;

	// Token: 0x04000296 RID: 662
	protected bool swigCMemOwn;
}
