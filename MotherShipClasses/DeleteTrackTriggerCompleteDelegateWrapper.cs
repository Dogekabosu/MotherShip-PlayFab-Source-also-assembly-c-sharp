using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000096 RID: 150
public class DeleteTrackTriggerCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600072C RID: 1836 RVA: 0x0001748F File Offset: 0x0001568F
	internal DeleteTrackTriggerCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteTrackTriggerCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600072D RID: 1837 RVA: 0x000174AB File Offset: 0x000156AB
	internal static HandleRef getCPtr(DeleteTrackTriggerCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600072E RID: 1838 RVA: 0x000174C2 File Offset: 0x000156C2
	internal static HandleRef swigRelease(DeleteTrackTriggerCompleteDelegateWrapper obj)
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

	// Token: 0x0600072F RID: 1839 RVA: 0x000174FC File Offset: 0x000156FC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteTrackTriggerCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000730 RID: 1840 RVA: 0x0001757C File Offset: 0x0001577C
	public DeleteTrackTriggerCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteTrackTriggerCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000731 RID: 1841 RVA: 0x0001759D File Offset: 0x0001579D
	private void SwigDirectorConnect()
	{
		DeleteTrackTriggerCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteTrackTriggerCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteTrackTriggerCompleteDelegateWrapper.SwigDelegateDeleteTrackTriggerCompleteDelegateWrapper_0(DeleteTrackTriggerCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteTrackTriggerCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000732 RID: 1842 RVA: 0x000175DC File Offset: 0x000157DC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteTrackTriggerCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000733 RID: 1843 RVA: 0x000176A9 File Offset: 0x000158A9
	[MonoPInvokeCallback(typeof(DeleteTrackTriggerCompleteDelegateWrapper.SwigDelegateDeleteTrackTriggerCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteTrackTriggerCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000169 RID: 361
	private HandleRef swigCPtr;

	// Token: 0x0400016A RID: 362
	protected static DeleteTrackTriggerCompleteDelegateWrapper selfInstance;

	// Token: 0x0400016B RID: 363
	private DeleteTrackTriggerCompleteDelegateWrapper.SwigDelegateDeleteTrackTriggerCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400016C RID: 364
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000330 RID: 816
	// (Invoke) Token: 0x060045C0 RID: 17856
	public delegate void SwigDelegateDeleteTrackTriggerCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
