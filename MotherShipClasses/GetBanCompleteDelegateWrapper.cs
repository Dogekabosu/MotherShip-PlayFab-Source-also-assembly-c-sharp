using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000B7 RID: 183
public class GetBanCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060008AB RID: 2219 RVA: 0x0001BB37 File Offset: 0x00019D37
	internal GetBanCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetBanCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x0001BB53 File Offset: 0x00019D53
	internal static HandleRef getCPtr(GetBanCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x0001BB6A File Offset: 0x00019D6A
	internal static HandleRef swigRelease(GetBanCompleteDelegateWrapper obj)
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

	// Token: 0x060008AE RID: 2222 RVA: 0x0001BBA4 File Offset: 0x00019DA4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetBanCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x0001BC24 File Offset: 0x00019E24
	public GetBanCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_GetBanCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x0001BC45 File Offset: 0x00019E45
	private void SwigDirectorConnect()
	{
		GetBanCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetBanCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetBanCompleteDelegateWrapper.SwigDelegateGetBanCompleteDelegateWrapper_0(GetBanCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetBanCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060008B1 RID: 2225 RVA: 0x0001BC84 File Offset: 0x00019E84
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetBanCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060008B2 RID: 2226 RVA: 0x0001BD51 File Offset: 0x00019F51
	[MonoPInvokeCallback(typeof(GetBanCompleteDelegateWrapper.SwigDelegateGetBanCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetBanCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040001B8 RID: 440
	private HandleRef swigCPtr;

	// Token: 0x040001B9 RID: 441
	protected static GetBanCompleteDelegateWrapper selfInstance;

	// Token: 0x040001BA RID: 442
	private GetBanCompleteDelegateWrapper.SwigDelegateGetBanCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040001BB RID: 443
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200033A RID: 826
	// (Invoke) Token: 0x060045EA RID: 17898
	public delegate void SwigDelegateGetBanCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
