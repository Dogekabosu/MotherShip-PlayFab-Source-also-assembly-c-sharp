using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000170 RID: 368
public class LoginCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600116C RID: 4460 RVA: 0x0003662C File Offset: 0x0003482C
	internal LoginCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.LoginCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x00036648 File Offset: 0x00034848
	internal static HandleRef getCPtr(LoginCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600116E RID: 4462 RVA: 0x0003665F File Offset: 0x0003485F
	internal static HandleRef swigRelease(LoginCompleteDelegateWrapper obj)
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

	// Token: 0x0600116F RID: 4463 RVA: 0x00036698 File Offset: 0x00034898
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LoginCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001170 RID: 4464 RVA: 0x00036718 File Offset: 0x00034918
	public LoginCompleteDelegateWrapper(MothershipClientApiClient clientApiClient) : this(MothershipApiPINVOKE.new_LoginCompleteDelegateWrapper__SWIG_0(MothershipClientApiClient.getCPtr(clientApiClient)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06001171 RID: 4465 RVA: 0x0003673F File Offset: 0x0003493F
	public LoginCompleteDelegateWrapper(LoginCompleteDelegateWrapper other) : this(MothershipApiPINVOKE.new_LoginCompleteDelegateWrapper__SWIG_1(LoginCompleteDelegateWrapper.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06001172 RID: 4466 RVA: 0x00036766 File Offset: 0x00034966
	private void SwigDirectorConnect()
	{
		LoginCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", LoginCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new LoginCompleteDelegateWrapper.SwigDelegateLoginCompleteDelegateWrapper_0(LoginCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.LoginCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x000367A4 File Offset: 0x000349A4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(LoginCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06001174 RID: 4468 RVA: 0x00036871 File Offset: 0x00034A71
	[MonoPInvokeCallback(typeof(LoginCompleteDelegateWrapper.SwigDelegateLoginCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		LoginCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000352 RID: 850
	private HandleRef swigCPtr;

	// Token: 0x04000353 RID: 851
	protected static LoginCompleteDelegateWrapper selfInstance;

	// Token: 0x04000354 RID: 852
	private LoginCompleteDelegateWrapper.SwigDelegateLoginCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000355 RID: 853
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000384 RID: 900
	// (Invoke) Token: 0x06004726 RID: 18214
	public delegate void SwigDelegateLoginCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
