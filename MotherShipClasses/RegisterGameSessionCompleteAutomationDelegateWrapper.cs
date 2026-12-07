using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020001FD RID: 509
public class RegisterGameSessionCompleteAutomationDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600389F RID: 14495 RVA: 0x00052CAC File Offset: 0x00050EAC
	internal RegisterGameSessionCompleteAutomationDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RegisterGameSessionCompleteAutomationDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060038A0 RID: 14496 RVA: 0x00052CC8 File Offset: 0x00050EC8
	internal static HandleRef getCPtr(RegisterGameSessionCompleteAutomationDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060038A1 RID: 14497 RVA: 0x00052CDF File Offset: 0x00050EDF
	internal static HandleRef swigRelease(RegisterGameSessionCompleteAutomationDelegateWrapper obj)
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

	// Token: 0x060038A2 RID: 14498 RVA: 0x00052D18 File Offset: 0x00050F18
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RegisterGameSessionCompleteAutomationDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060038A3 RID: 14499 RVA: 0x00052D98 File Offset: 0x00050F98
	public RegisterGameSessionCompleteAutomationDelegateWrapper() : this(MothershipApiPINVOKE.new_RegisterGameSessionCompleteAutomationDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060038A4 RID: 14500 RVA: 0x00052DB9 File Offset: 0x00050FB9
	private void SwigDirectorConnect()
	{
		RegisterGameSessionCompleteAutomationDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", RegisterGameSessionCompleteAutomationDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new RegisterGameSessionCompleteAutomationDelegateWrapper.SwigDelegateRegisterGameSessionCompleteAutomationDelegateWrapper_0(RegisterGameSessionCompleteAutomationDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.RegisterGameSessionCompleteAutomationDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060038A5 RID: 14501 RVA: 0x00052DF8 File Offset: 0x00050FF8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(RegisterGameSessionCompleteAutomationDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060038A6 RID: 14502 RVA: 0x00052EC5 File Offset: 0x000510C5
	[MonoPInvokeCallback(typeof(RegisterGameSessionCompleteAutomationDelegateWrapper.SwigDelegateRegisterGameSessionCompleteAutomationDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		RegisterGameSessionCompleteAutomationDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000495 RID: 1173
	private HandleRef swigCPtr;

	// Token: 0x04000496 RID: 1174
	protected static RegisterGameSessionCompleteAutomationDelegateWrapper selfInstance;

	// Token: 0x04000497 RID: 1175
	private RegisterGameSessionCompleteAutomationDelegateWrapper.SwigDelegateRegisterGameSessionCompleteAutomationDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000498 RID: 1176
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003AD RID: 941
	// (Invoke) Token: 0x06004815 RID: 18453
	public delegate void SwigDelegateRegisterGameSessionCompleteAutomationDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
