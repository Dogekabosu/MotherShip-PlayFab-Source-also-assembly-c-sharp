using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000036 RID: 54
public class CreateAccountAssociationDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060002F9 RID: 761 RVA: 0x0000A857 File Offset: 0x00008A57
	internal CreateAccountAssociationDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateAccountAssociationDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060002FA RID: 762 RVA: 0x0000A873 File Offset: 0x00008A73
	internal static HandleRef getCPtr(CreateAccountAssociationDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060002FB RID: 763 RVA: 0x0000A88A File Offset: 0x00008A8A
	internal static HandleRef swigRelease(CreateAccountAssociationDelegateWrapper obj)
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

	// Token: 0x060002FC RID: 764 RVA: 0x0000A8C4 File Offset: 0x00008AC4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateAccountAssociationDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060002FD RID: 765 RVA: 0x0000A944 File Offset: 0x00008B44
	public CreateAccountAssociationDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateAccountAssociationDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060002FE RID: 766 RVA: 0x0000A965 File Offset: 0x00008B65
	private void SwigDirectorConnect()
	{
		CreateAccountAssociationDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateAccountAssociationDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateAccountAssociationDelegateWrapper.SwigDelegateCreateAccountAssociationDelegateWrapper_0(CreateAccountAssociationDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateAccountAssociationDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060002FF RID: 767 RVA: 0x0000A9A4 File Offset: 0x00008BA4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateAccountAssociationDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000300 RID: 768 RVA: 0x0000AA71 File Offset: 0x00008C71
	[MonoPInvokeCallback(typeof(CreateAccountAssociationDelegateWrapper.SwigDelegateCreateAccountAssociationDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateAccountAssociationDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000080 RID: 128
	private HandleRef swigCPtr;

	// Token: 0x04000081 RID: 129
	protected static CreateAccountAssociationDelegateWrapper selfInstance;

	// Token: 0x04000082 RID: 130
	private CreateAccountAssociationDelegateWrapper.SwigDelegateCreateAccountAssociationDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000083 RID: 131
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200030D RID: 781
	// (Invoke) Token: 0x06004534 RID: 17716
	public delegate void SwigDelegateCreateAccountAssociationDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
