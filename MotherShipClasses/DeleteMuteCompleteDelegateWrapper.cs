using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000083 RID: 131
public class DeleteMuteCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000669 RID: 1641 RVA: 0x00014D74 File Offset: 0x00012F74
	internal DeleteMuteCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteMuteCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600066A RID: 1642 RVA: 0x00014D90 File Offset: 0x00012F90
	internal static HandleRef getCPtr(DeleteMuteCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600066B RID: 1643 RVA: 0x00014DA7 File Offset: 0x00012FA7
	internal static HandleRef swigRelease(DeleteMuteCompleteDelegateWrapper obj)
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

	// Token: 0x0600066C RID: 1644 RVA: 0x00014DE0 File Offset: 0x00012FE0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteMuteCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600066D RID: 1645 RVA: 0x00014E60 File Offset: 0x00013060
	public DeleteMuteCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteMuteCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600066E RID: 1646 RVA: 0x00014E81 File Offset: 0x00013081
	private void SwigDirectorConnect()
	{
		DeleteMuteCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteMuteCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteMuteCompleteDelegateWrapper.SwigDelegateDeleteMuteCompleteDelegateWrapper_0(DeleteMuteCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteMuteCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600066F RID: 1647 RVA: 0x00014EC0 File Offset: 0x000130C0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteMuteCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000670 RID: 1648 RVA: 0x00014F8D File Offset: 0x0001318D
	[MonoPInvokeCallback(typeof(DeleteMuteCompleteDelegateWrapper.SwigDelegateDeleteMuteCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteMuteCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400013E RID: 318
	private HandleRef swigCPtr;

	// Token: 0x0400013F RID: 319
	protected static DeleteMuteCompleteDelegateWrapper selfInstance;

	// Token: 0x04000140 RID: 320
	private DeleteMuteCompleteDelegateWrapper.SwigDelegateDeleteMuteCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000141 RID: 321
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000328 RID: 808
	// (Invoke) Token: 0x060045A0 RID: 17824
	public delegate void SwigDelegateDeleteMuteCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
