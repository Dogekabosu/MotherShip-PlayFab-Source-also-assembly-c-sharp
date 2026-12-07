using System;
using System.Runtime.InteropServices;

// Token: 0x020001C4 RID: 452
public class MothershipUserData : MothershipResponse
{
	// Token: 0x06003370 RID: 13168 RVA: 0x000464BD File Offset: 0x000446BD
	internal MothershipUserData(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipUserData_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003371 RID: 13169 RVA: 0x000464D9 File Offset: 0x000446D9
	internal static HandleRef getCPtr(MothershipUserData obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003372 RID: 13170 RVA: 0x000464F0 File Offset: 0x000446F0
	internal static HandleRef swigRelease(MothershipUserData obj)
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

	// Token: 0x06003373 RID: 13171 RVA: 0x00046528 File Offset: 0x00044728
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipUserData(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170003BF RID: 959
	// (get) Token: 0x06003375 RID: 13173 RVA: 0x000465C3 File Offset: 0x000447C3
	// (set) Token: 0x06003374 RID: 13172 RVA: 0x000465A8 File Offset: 0x000447A8
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserData_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserData_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003C0 RID: 960
	// (get) Token: 0x06003377 RID: 13175 RVA: 0x000465F8 File Offset: 0x000447F8
	// (set) Token: 0x06003376 RID: 13174 RVA: 0x000465DD File Offset: 0x000447DD
	public string metadata_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserData_metadata_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserData_metadata_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003C1 RID: 961
	// (get) Token: 0x06003379 RID: 13177 RVA: 0x0004662D File Offset: 0x0004482D
	// (set) Token: 0x06003378 RID: 13176 RVA: 0x00046612 File Offset: 0x00044812
	public string key_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserData_key_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserData_key_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003C2 RID: 962
	// (get) Token: 0x0600337B RID: 13179 RVA: 0x00046662 File Offset: 0x00044862
	// (set) Token: 0x0600337A RID: 13178 RVA: 0x00046647 File Offset: 0x00044847
	public string user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserData_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserData_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003C3 RID: 963
	// (get) Token: 0x0600337D RID: 13181 RVA: 0x00046697 File Offset: 0x00044897
	// (set) Token: 0x0600337C RID: 13180 RVA: 0x0004667C File Offset: 0x0004487C
	public string value
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserData_value_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserData_value_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003C4 RID: 964
	// (get) Token: 0x0600337F RID: 13183 RVA: 0x000466CC File Offset: 0x000448CC
	// (set) Token: 0x0600337E RID: 13182 RVA: 0x000466B1 File Offset: 0x000448B1
	public int generation
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipUserData_generation_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserData_generation_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003C5 RID: 965
	// (get) Token: 0x06003381 RID: 13185 RVA: 0x00046701 File Offset: 0x00044901
	// (set) Token: 0x06003380 RID: 13184 RVA: 0x000466E6 File Offset: 0x000448E6
	public string created_by
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserData_created_by_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserData_created_by_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003C6 RID: 966
	// (get) Token: 0x06003383 RID: 13187 RVA: 0x00046736 File Offset: 0x00044936
	// (set) Token: 0x06003382 RID: 13186 RVA: 0x0004671B File Offset: 0x0004491B
	public string last_written_by
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserData_last_written_by_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserData_last_written_by_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003C7 RID: 967
	// (get) Token: 0x06003385 RID: 13189 RVA: 0x0004676B File Offset: 0x0004496B
	// (set) Token: 0x06003384 RID: 13188 RVA: 0x00046750 File Offset: 0x00044950
	public string created_time
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserData_created_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserData_created_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003C8 RID: 968
	// (get) Token: 0x06003387 RID: 13191 RVA: 0x000467A0 File Offset: 0x000449A0
	// (set) Token: 0x06003386 RID: 13190 RVA: 0x00046785 File Offset: 0x00044985
	public string last_updated_time
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserData_last_updated_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserData_last_updated_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003388 RID: 13192 RVA: 0x000467BA File Offset: 0x000449BA
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipUserData_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003389 RID: 13193 RVA: 0x000467D5 File Offset: 0x000449D5
	public MothershipUserData() : this(MothershipApiPINVOKE.new_MothershipUserData(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000407 RID: 1031
	private HandleRef swigCPtr;
}
