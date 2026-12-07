using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000013 RID: 19
public class AuthRefreshRequiredDelegateWrapper : IDisposable
{
	// Token: 0x06000176 RID: 374 RVA: 0x00005B5B File Offset: 0x00003D5B
	internal AuthRefreshRequiredDelegateWrapper(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00005B77 File Offset: 0x00003D77
	internal static HandleRef getCPtr(AuthRefreshRequiredDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00005B8E File Offset: 0x00003D8E
	internal static HandleRef swigRelease(AuthRefreshRequiredDelegateWrapper obj)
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

	// Token: 0x06000179 RID: 377 RVA: 0x00005BC8 File Offset: 0x00003DC8
	~AuthRefreshRequiredDelegateWrapper()
	{
		this.Dispose(false);
	}

	// Token: 0x0600017A RID: 378 RVA: 0x00005BF8 File Offset: 0x00003DF8
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00005C08 File Offset: 0x00003E08
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AuthRefreshRequiredDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600017C RID: 380 RVA: 0x00005C80 File Offset: 0x00003E80
	public virtual void AuthRefreshRequired(string arg0)
	{
		MothershipApiPINVOKE.AuthRefreshRequiredDelegateWrapper_AuthRefreshRequired(this.swigCPtr, arg0);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600017D RID: 381 RVA: 0x00005C9B File Offset: 0x00003E9B
	public AuthRefreshRequiredDelegateWrapper() : this(MothershipApiPINVOKE.new_AuthRefreshRequiredDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600017E RID: 382 RVA: 0x00005CBC File Offset: 0x00003EBC
	private void SwigDirectorConnect()
	{
		AuthRefreshRequiredDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("AuthRefreshRequired", AuthRefreshRequiredDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new AuthRefreshRequiredDelegateWrapper.SwigDelegateAuthRefreshRequiredDelegateWrapper_0(AuthRefreshRequiredDelegateWrapper.SwigDirectorMethodAuthRefreshRequired);
		}
		MothershipApiPINVOKE.AuthRefreshRequiredDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00005CFC File Offset: 0x00003EFC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(AuthRefreshRequiredDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00005DC9 File Offset: 0x00003FC9
	[MonoPInvokeCallback(typeof(AuthRefreshRequiredDelegateWrapper.SwigDelegateAuthRefreshRequiredDelegateWrapper_0))]
	private static void SwigDirectorMethodAuthRefreshRequired(string arg0)
	{
		AuthRefreshRequiredDelegateWrapper.selfInstance.AuthRefreshRequired(arg0);
	}

	// Token: 0x04000030 RID: 48
	private HandleRef swigCPtr;

	// Token: 0x04000031 RID: 49
	protected static AuthRefreshRequiredDelegateWrapper selfInstance;

	// Token: 0x04000032 RID: 50
	protected bool swigCMemOwn;

	// Token: 0x04000033 RID: 51
	private AuthRefreshRequiredDelegateWrapper.SwigDelegateAuthRefreshRequiredDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000034 RID: 52
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(string)
	};

	// Token: 0x020002FF RID: 767
	// (Invoke) Token: 0x060044FA RID: 17658
	public delegate void SwigDelegateAuthRefreshRequiredDelegateWrapper_0(string arg0);
}
