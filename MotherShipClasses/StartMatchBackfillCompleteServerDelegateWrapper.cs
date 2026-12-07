using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200023D RID: 573
public class StartMatchBackfillCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003B68 RID: 15208 RVA: 0x0005B50C File Offset: 0x0005970C
	internal StartMatchBackfillCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StartMatchBackfillCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003B69 RID: 15209 RVA: 0x0005B528 File Offset: 0x00059728
	internal static HandleRef getCPtr(StartMatchBackfillCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003B6A RID: 15210 RVA: 0x0005B53F File Offset: 0x0005973F
	internal static HandleRef swigRelease(StartMatchBackfillCompleteServerDelegateWrapper obj)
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

	// Token: 0x06003B6B RID: 15211 RVA: 0x0005B578 File Offset: 0x00059778
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StartMatchBackfillCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003B6C RID: 15212 RVA: 0x0005B5F8 File Offset: 0x000597F8
	public StartMatchBackfillCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_StartMatchBackfillCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003B6D RID: 15213 RVA: 0x0005B619 File Offset: 0x00059819
	private void SwigDirectorConnect()
	{
		StartMatchBackfillCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", StartMatchBackfillCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new StartMatchBackfillCompleteServerDelegateWrapper.SwigDelegateStartMatchBackfillCompleteServerDelegateWrapper_0(StartMatchBackfillCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.StartMatchBackfillCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003B6E RID: 15214 RVA: 0x0005B658 File Offset: 0x00059858
	private bool SwigDerivedClassHasMethod(string methodName, Type[] methodTypes)
	{
		foreach (MethodInfo methodInfo in base.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
		{
			if (!(methodInfo.DeclaringType == null) && !(methodInfo.Name != methodName))
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length == methodTypes.Length)
				{
					bool flag = true;
					for (int j = 0; j < parameters.Length; j++)
					{
						if (parameters[j].ParameterType != methodTypes[j])
						{
							flag = false;
							break;
						}
					}
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(StartMatchBackfillCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003B6F RID: 15215 RVA: 0x0005B725 File Offset: 0x00059925
	[MonoPInvokeCallback(typeof(StartMatchBackfillCompleteServerDelegateWrapper.SwigDelegateStartMatchBackfillCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		StartMatchBackfillCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400051D RID: 1309
	private HandleRef swigCPtr;

	// Token: 0x0400051E RID: 1310
	protected static StartMatchBackfillCompleteServerDelegateWrapper selfInstance;

	// Token: 0x0400051F RID: 1311
	private StartMatchBackfillCompleteServerDelegateWrapper.SwigDelegateStartMatchBackfillCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000520 RID: 1312
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003C4 RID: 964
	// (Invoke) Token: 0x06004873 RID: 18547
	public delegate void SwigDelegateStartMatchBackfillCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
