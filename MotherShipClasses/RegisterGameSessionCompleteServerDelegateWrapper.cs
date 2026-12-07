using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020001FE RID: 510
public class RegisterGameSessionCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060038A8 RID: 14504 RVA: 0x00052F30 File Offset: 0x00051130
	internal RegisterGameSessionCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RegisterGameSessionCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060038A9 RID: 14505 RVA: 0x00052F4C File Offset: 0x0005114C
	internal static HandleRef getCPtr(RegisterGameSessionCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060038AA RID: 14506 RVA: 0x00052F63 File Offset: 0x00051163
	internal static HandleRef swigRelease(RegisterGameSessionCompleteServerDelegateWrapper obj)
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

	// Token: 0x060038AB RID: 14507 RVA: 0x00052F9C File Offset: 0x0005119C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RegisterGameSessionCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060038AC RID: 14508 RVA: 0x0005301C File Offset: 0x0005121C
	public RegisterGameSessionCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_RegisterGameSessionCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060038AD RID: 14509 RVA: 0x0005303D File Offset: 0x0005123D
	private void SwigDirectorConnect()
	{
		RegisterGameSessionCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", RegisterGameSessionCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new RegisterGameSessionCompleteServerDelegateWrapper.SwigDelegateRegisterGameSessionCompleteServerDelegateWrapper_0(RegisterGameSessionCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.RegisterGameSessionCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060038AE RID: 14510 RVA: 0x0005307C File Offset: 0x0005127C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(RegisterGameSessionCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060038AF RID: 14511 RVA: 0x00053149 File Offset: 0x00051349
	[MonoPInvokeCallback(typeof(RegisterGameSessionCompleteServerDelegateWrapper.SwigDelegateRegisterGameSessionCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		RegisterGameSessionCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000499 RID: 1177
	private HandleRef swigCPtr;

	// Token: 0x0400049A RID: 1178
	protected static RegisterGameSessionCompleteServerDelegateWrapper selfInstance;

	// Token: 0x0400049B RID: 1179
	private RegisterGameSessionCompleteServerDelegateWrapper.SwigDelegateRegisterGameSessionCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400049C RID: 1180
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003AE RID: 942
	// (Invoke) Token: 0x06004819 RID: 18457
	public delegate void SwigDelegateRegisterGameSessionCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
