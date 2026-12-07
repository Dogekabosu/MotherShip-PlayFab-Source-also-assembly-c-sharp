using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000C1 RID: 193
public class GetEnvironmentCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600090A RID: 2314 RVA: 0x0001CE20 File Offset: 0x0001B020
	internal GetEnvironmentCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetEnvironmentCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600090B RID: 2315 RVA: 0x0001CE3C File Offset: 0x0001B03C
	internal static HandleRef getCPtr(GetEnvironmentCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600090C RID: 2316 RVA: 0x0001CE53 File Offset: 0x0001B053
	internal static HandleRef swigRelease(GetEnvironmentCompleteDelegateWrapper obj)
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

	// Token: 0x0600090D RID: 2317 RVA: 0x0001CE8C File Offset: 0x0001B08C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetEnvironmentCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600090E RID: 2318 RVA: 0x0001CF0C File Offset: 0x0001B10C
	public GetEnvironmentCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_GetEnvironmentCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600090F RID: 2319 RVA: 0x0001CF2D File Offset: 0x0001B12D
	private void SwigDirectorConnect()
	{
		GetEnvironmentCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetEnvironmentCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetEnvironmentCompleteDelegateWrapper.SwigDelegateGetEnvironmentCompleteDelegateWrapper_0(GetEnvironmentCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetEnvironmentCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000910 RID: 2320 RVA: 0x0001CF6C File Offset: 0x0001B16C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetEnvironmentCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000911 RID: 2321 RVA: 0x0001D039 File Offset: 0x0001B239
	[MonoPInvokeCallback(typeof(GetEnvironmentCompleteDelegateWrapper.SwigDelegateGetEnvironmentCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetEnvironmentCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040001CB RID: 459
	private HandleRef swigCPtr;

	// Token: 0x040001CC RID: 460
	protected static GetEnvironmentCompleteDelegateWrapper selfInstance;

	// Token: 0x040001CD RID: 461
	private GetEnvironmentCompleteDelegateWrapper.SwigDelegateGetEnvironmentCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040001CE RID: 462
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200033D RID: 829
	// (Invoke) Token: 0x060045F6 RID: 17910
	public delegate void SwigDelegateGetEnvironmentCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
