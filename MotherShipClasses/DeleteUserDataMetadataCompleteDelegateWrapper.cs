using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200009C RID: 156
public class DeleteUserDataMetadataCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000765 RID: 1893 RVA: 0x000181E3 File Offset: 0x000163E3
	internal DeleteUserDataMetadataCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteUserDataMetadataCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x000181FF File Offset: 0x000163FF
	internal static HandleRef getCPtr(DeleteUserDataMetadataCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x00018216 File Offset: 0x00016416
	internal static HandleRef swigRelease(DeleteUserDataMetadataCompleteDelegateWrapper obj)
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

	// Token: 0x06000768 RID: 1896 RVA: 0x00018250 File Offset: 0x00016450
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteUserDataMetadataCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000769 RID: 1897 RVA: 0x000182D0 File Offset: 0x000164D0
	public DeleteUserDataMetadataCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteUserDataMetadataCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600076A RID: 1898 RVA: 0x000182F1 File Offset: 0x000164F1
	private void SwigDirectorConnect()
	{
		DeleteUserDataMetadataCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteUserDataMetadataCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteUserDataMetadataCompleteDelegateWrapper.SwigDelegateDeleteUserDataMetadataCompleteDelegateWrapper_0(DeleteUserDataMetadataCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteUserDataMetadataCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600076B RID: 1899 RVA: 0x00018330 File Offset: 0x00016530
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteUserDataMetadataCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600076C RID: 1900 RVA: 0x000183FD File Offset: 0x000165FD
	[MonoPInvokeCallback(typeof(DeleteUserDataMetadataCompleteDelegateWrapper.SwigDelegateDeleteUserDataMetadataCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteUserDataMetadataCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400017B RID: 379
	private HandleRef swigCPtr;

	// Token: 0x0400017C RID: 380
	protected static DeleteUserDataMetadataCompleteDelegateWrapper selfInstance;

	// Token: 0x0400017D RID: 381
	private DeleteUserDataMetadataCompleteDelegateWrapper.SwigDelegateDeleteUserDataMetadataCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400017E RID: 382
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000334 RID: 820
	// (Invoke) Token: 0x060045D0 RID: 17872
	public delegate void SwigDelegateDeleteUserDataMetadataCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
