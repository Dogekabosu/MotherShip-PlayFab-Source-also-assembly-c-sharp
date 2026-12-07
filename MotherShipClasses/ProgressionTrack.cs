using System;
using System.Runtime.InteropServices;

// Token: 0x020001EE RID: 494
public class ProgressionTrack : IDisposable
{
	// Token: 0x06003745 RID: 14149 RVA: 0x0004F817 File Offset: 0x0004DA17
	internal ProgressionTrack(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003746 RID: 14150 RVA: 0x0004F833 File Offset: 0x0004DA33
	internal static HandleRef getCPtr(ProgressionTrack obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003747 RID: 14151 RVA: 0x0004F84A File Offset: 0x0004DA4A
	internal static HandleRef swigRelease(ProgressionTrack obj)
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

	// Token: 0x06003748 RID: 14152 RVA: 0x0004F884 File Offset: 0x0004DA84
	~ProgressionTrack()
	{
		this.Dispose(false);
	}

	// Token: 0x06003749 RID: 14153 RVA: 0x0004F8B4 File Offset: 0x0004DAB4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600374A RID: 14154 RVA: 0x0004F8C4 File Offset: 0x0004DAC4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ProgressionTrack(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000472 RID: 1138
	// (get) Token: 0x0600374C RID: 14156 RVA: 0x0004F957 File Offset: 0x0004DB57
	// (set) Token: 0x0600374B RID: 14155 RVA: 0x0004F93C File Offset: 0x0004DB3C
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTrack_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTrack_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000473 RID: 1139
	// (get) Token: 0x0600374E RID: 14158 RVA: 0x0004F98C File Offset: 0x0004DB8C
	// (set) Token: 0x0600374D RID: 14157 RVA: 0x0004F971 File Offset: 0x0004DB71
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTrack_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTrack_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000474 RID: 1140
	// (get) Token: 0x06003750 RID: 14160 RVA: 0x0004F9C1 File Offset: 0x0004DBC1
	// (set) Token: 0x0600374F RID: 14159 RVA: 0x0004F9A6 File Offset: 0x0004DBA6
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTrack_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTrack_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000475 RID: 1141
	// (get) Token: 0x06003752 RID: 14162 RVA: 0x0004F9F6 File Offset: 0x0004DBF6
	// (set) Token: 0x06003751 RID: 14161 RVA: 0x0004F9DB File Offset: 0x0004DBDB
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTrack_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTrack_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000476 RID: 1142
	// (get) Token: 0x06003754 RID: 14164 RVA: 0x0004FA2B File Offset: 0x0004DC2B
	// (set) Token: 0x06003753 RID: 14163 RVA: 0x0004FA10 File Offset: 0x0004DC10
	public int maximum
	{
		get
		{
			int result = MothershipApiPINVOKE.ProgressionTrack_maximum_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTrack_maximum_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003755 RID: 14165 RVA: 0x0004FA45 File Offset: 0x0004DC45
	public bool ParseFromString(string string_)
	{
		bool result = MothershipApiPINVOKE.ProgressionTrack_ParseFromString(this.swigCPtr, string_);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003756 RID: 14166 RVA: 0x0004FA60 File Offset: 0x0004DC60
	public ProgressionTrack() : this(MothershipApiPINVOKE.new_ProgressionTrack(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000478 RID: 1144
	private HandleRef swigCPtr;

	// Token: 0x04000479 RID: 1145
	protected bool swigCMemOwn;
}
