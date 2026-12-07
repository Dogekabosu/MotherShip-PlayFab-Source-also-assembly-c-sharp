using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000099 RID: 153
public class DeleteUserDataCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600074C RID: 1868 RVA: 0x00017B94 File Offset: 0x00015D94
	internal DeleteUserDataCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteUserDataCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600074D RID: 1869 RVA: 0x00017BB0 File Offset: 0x00015DB0
	internal static HandleRef getCPtr(DeleteUserDataCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600074E RID: 1870 RVA: 0x00017BC7 File Offset: 0x00015DC7
	internal static HandleRef swigRelease(DeleteUserDataCompleteClientDelegateWrapper obj)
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

	// Token: 0x0600074F RID: 1871 RVA: 0x00017C00 File Offset: 0x00015E00
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteUserDataCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000750 RID: 1872 RVA: 0x00017C80 File Offset: 0x00015E80
	public DeleteUserDataCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteUserDataCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000751 RID: 1873 RVA: 0x00017CA1 File Offset: 0x00015EA1
	private void SwigDirectorConnect()
	{
		DeleteUserDataCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteUserDataCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteUserDataCompleteClientDelegateWrapper.SwigDelegateDeleteUserDataCompleteClientDelegateWrapper_0(DeleteUserDataCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteUserDataCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000752 RID: 1874 RVA: 0x00017CE0 File Offset: 0x00015EE0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteUserDataCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000753 RID: 1875 RVA: 0x00017DAD File Offset: 0x00015FAD
	[MonoPInvokeCallback(typeof(DeleteUserDataCompleteClientDelegateWrapper.SwigDelegateDeleteUserDataCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteUserDataCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000172 RID: 370
	private HandleRef swigCPtr;

	// Token: 0x04000173 RID: 371
	protected static DeleteUserDataCompleteClientDelegateWrapper selfInstance;

	// Token: 0x04000174 RID: 372
	private DeleteUserDataCompleteClientDelegateWrapper.SwigDelegateDeleteUserDataCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000175 RID: 373
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000332 RID: 818
	// (Invoke) Token: 0x060045C8 RID: 17864
	public delegate void SwigDelegateDeleteUserDataCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
