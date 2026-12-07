using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000098 RID: 152
public class DeleteUserDataCompleteAutomationDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000743 RID: 1859 RVA: 0x0001790F File Offset: 0x00015B0F
	internal DeleteUserDataCompleteAutomationDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteUserDataCompleteAutomationDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000744 RID: 1860 RVA: 0x0001792B File Offset: 0x00015B2B
	internal static HandleRef getCPtr(DeleteUserDataCompleteAutomationDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000745 RID: 1861 RVA: 0x00017942 File Offset: 0x00015B42
	internal static HandleRef swigRelease(DeleteUserDataCompleteAutomationDelegateWrapper obj)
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

	// Token: 0x06000746 RID: 1862 RVA: 0x0001797C File Offset: 0x00015B7C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteUserDataCompleteAutomationDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000747 RID: 1863 RVA: 0x000179FC File Offset: 0x00015BFC
	public DeleteUserDataCompleteAutomationDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteUserDataCompleteAutomationDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000748 RID: 1864 RVA: 0x00017A1D File Offset: 0x00015C1D
	private void SwigDirectorConnect()
	{
		DeleteUserDataCompleteAutomationDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteUserDataCompleteAutomationDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteUserDataCompleteAutomationDelegateWrapper.SwigDelegateDeleteUserDataCompleteAutomationDelegateWrapper_0(DeleteUserDataCompleteAutomationDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteUserDataCompleteAutomationDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000749 RID: 1865 RVA: 0x00017A5C File Offset: 0x00015C5C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteUserDataCompleteAutomationDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600074A RID: 1866 RVA: 0x00017B29 File Offset: 0x00015D29
	[MonoPInvokeCallback(typeof(DeleteUserDataCompleteAutomationDelegateWrapper.SwigDelegateDeleteUserDataCompleteAutomationDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteUserDataCompleteAutomationDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400016E RID: 366
	private HandleRef swigCPtr;

	// Token: 0x0400016F RID: 367
	protected static DeleteUserDataCompleteAutomationDelegateWrapper selfInstance;

	// Token: 0x04000170 RID: 368
	private DeleteUserDataCompleteAutomationDelegateWrapper.SwigDelegateDeleteUserDataCompleteAutomationDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000171 RID: 369
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000331 RID: 817
	// (Invoke) Token: 0x060045C4 RID: 17860
	public delegate void SwigDelegateDeleteUserDataCompleteAutomationDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
