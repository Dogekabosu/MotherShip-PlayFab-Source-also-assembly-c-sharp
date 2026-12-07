using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000297 RID: 663
public class UpdateProgressionTrackBindingsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060040A3 RID: 16547 RVA: 0x0006900C File Offset: 0x0006720C
	internal UpdateProgressionTrackBindingsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateProgressionTrackBindingsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060040A4 RID: 16548 RVA: 0x00069028 File Offset: 0x00067228
	internal static HandleRef getCPtr(UpdateProgressionTrackBindingsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060040A5 RID: 16549 RVA: 0x0006903F File Offset: 0x0006723F
	internal static HandleRef swigRelease(UpdateProgressionTrackBindingsCompleteDelegateWrapper obj)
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

	// Token: 0x060040A6 RID: 16550 RVA: 0x00069078 File Offset: 0x00067278
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateProgressionTrackBindingsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060040A7 RID: 16551 RVA: 0x000690F8 File Offset: 0x000672F8
	public UpdateProgressionTrackBindingsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateProgressionTrackBindingsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060040A8 RID: 16552 RVA: 0x00069119 File Offset: 0x00067319
	private void SwigDirectorConnect()
	{
		UpdateProgressionTrackBindingsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateProgressionTrackBindingsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateProgressionTrackBindingsCompleteDelegateWrapper.SwigDelegateUpdateProgressionTrackBindingsCompleteDelegateWrapper_0(UpdateProgressionTrackBindingsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateProgressionTrackBindingsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060040A9 RID: 16553 RVA: 0x00069158 File Offset: 0x00067358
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateProgressionTrackBindingsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060040AA RID: 16554 RVA: 0x00069225 File Offset: 0x00067425
	[MonoPInvokeCallback(typeof(UpdateProgressionTrackBindingsCompleteDelegateWrapper.SwigDelegateUpdateProgressionTrackBindingsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateProgressionTrackBindingsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005B9 RID: 1465
	private HandleRef swigCPtr;

	// Token: 0x040005BA RID: 1466
	protected static UpdateProgressionTrackBindingsCompleteDelegateWrapper selfInstance;

	// Token: 0x040005BB RID: 1467
	private UpdateProgressionTrackBindingsCompleteDelegateWrapper.SwigDelegateUpdateProgressionTrackBindingsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005BC RID: 1468
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003E1 RID: 993
	// (Invoke) Token: 0x06004901 RID: 18689
	public delegate void SwigDelegateUpdateProgressionTrackBindingsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
