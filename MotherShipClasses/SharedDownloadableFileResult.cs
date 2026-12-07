using System;
using System.Runtime.InteropServices;

// Token: 0x02000236 RID: 566
public class SharedDownloadableFileResult : MothershipResponse
{
	// Token: 0x06003AF4 RID: 15092 RVA: 0x0005A388 File Offset: 0x00058588
	internal SharedDownloadableFileResult(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SharedDownloadableFileResult_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003AF5 RID: 15093 RVA: 0x0005A3A4 File Offset: 0x000585A4
	internal static HandleRef getCPtr(SharedDownloadableFileResult obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003AF6 RID: 15094 RVA: 0x0005A3BB File Offset: 0x000585BB
	internal static HandleRef swigRelease(SharedDownloadableFileResult obj)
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

	// Token: 0x06003AF7 RID: 15095 RVA: 0x0005A3F4 File Offset: 0x000585F4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SharedDownloadableFileResult(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003AF8 RID: 15096 RVA: 0x0005A474 File Offset: 0x00058674
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.SharedDownloadableFileResult_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003AF9 RID: 15097 RVA: 0x0005A490 File Offset: 0x00058690
	public static SharedDownloadableFileResult FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.SharedDownloadableFileResult_FromMothershipResponse(MothershipResponse.getCPtr(response));
		SharedDownloadableFileResult result = (intPtr == IntPtr.Zero) ? null : new SharedDownloadableFileResult(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000506 RID: 1286
	// (get) Token: 0x06003AFB RID: 15099 RVA: 0x0005A4E8 File Offset: 0x000586E8
	// (set) Token: 0x06003AFA RID: 15098 RVA: 0x0005A4CD File Offset: 0x000586CD
	public string file_id
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedDownloadableFileResult_file_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedDownloadableFileResult_file_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000507 RID: 1287
	// (get) Token: 0x06003AFD RID: 15101 RVA: 0x0005A51D File Offset: 0x0005871D
	// (set) Token: 0x06003AFC RID: 15100 RVA: 0x0005A502 File Offset: 0x00058702
	public string file_name
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedDownloadableFileResult_file_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedDownloadableFileResult_file_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000508 RID: 1288
	// (get) Token: 0x06003AFF RID: 15103 RVA: 0x0005A558 File Offset: 0x00058758
	// (set) Token: 0x06003AFE RID: 15102 RVA: 0x0005A537 File Offset: 0x00058737
	public StringVector aliases
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.SharedDownloadableFileResult_aliases_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedDownloadableFileResult_aliases_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000509 RID: 1289
	// (get) Token: 0x06003B01 RID: 15105 RVA: 0x0005A5B0 File Offset: 0x000587B0
	// (set) Token: 0x06003B00 RID: 15104 RVA: 0x0005A595 File Offset: 0x00058795
	public string version
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedDownloadableFileResult_version_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedDownloadableFileResult_version_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700050A RID: 1290
	// (get) Token: 0x06003B03 RID: 15107 RVA: 0x0005A5EC File Offset: 0x000587EC
	// (set) Token: 0x06003B02 RID: 15106 RVA: 0x0005A5CA File Offset: 0x000587CA
	public StringKeyValueMap tags
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.SharedDownloadableFileResult_tags_get(this.swigCPtr);
			StringKeyValueMap result = (intPtr == IntPtr.Zero) ? null : new StringKeyValueMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedDownloadableFileResult_tags_set(this.swigCPtr, StringKeyValueMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700050B RID: 1291
	// (get) Token: 0x06003B05 RID: 15109 RVA: 0x0005A644 File Offset: 0x00058844
	// (set) Token: 0x06003B04 RID: 15108 RVA: 0x0005A629 File Offset: 0x00058829
	public string url
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedDownloadableFileResult_url_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedDownloadableFileResult_url_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003B06 RID: 15110 RVA: 0x0005A65E File Offset: 0x0005885E
	public SharedDownloadableFileResult() : this(MothershipApiPINVOKE.new_SharedDownloadableFileResult(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000514 RID: 1300
	private HandleRef swigCPtr;
}
