using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020002B0 RID: 688
public class UpdateTrackTriggerCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060041BD RID: 16829 RVA: 0x0006C679 File Offset: 0x0006A879
	internal UpdateTrackTriggerCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateTrackTriggerCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060041BE RID: 16830 RVA: 0x0006C695 File Offset: 0x0006A895
	internal static HandleRef getCPtr(UpdateTrackTriggerCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060041BF RID: 16831 RVA: 0x0006C6AC File Offset: 0x0006A8AC
	internal static HandleRef swigRelease(UpdateTrackTriggerCompleteDelegateWrapper obj)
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

	// Token: 0x060041C0 RID: 16832 RVA: 0x0006C6E4 File Offset: 0x0006A8E4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateTrackTriggerCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060041C1 RID: 16833 RVA: 0x0006C764 File Offset: 0x0006A964
	public UpdateTrackTriggerCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateTrackTriggerCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060041C2 RID: 16834 RVA: 0x0006C785 File Offset: 0x0006A985
	private void SwigDirectorConnect()
	{
		UpdateTrackTriggerCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateTrackTriggerCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateTrackTriggerCompleteDelegateWrapper.SwigDelegateUpdateTrackTriggerCompleteDelegateWrapper_0(UpdateTrackTriggerCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateTrackTriggerCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060041C3 RID: 16835 RVA: 0x0006C7C4 File Offset: 0x0006A9C4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateTrackTriggerCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060041C4 RID: 16836 RVA: 0x0006C891 File Offset: 0x0006AA91
	[MonoPInvokeCallback(typeof(UpdateTrackTriggerCompleteDelegateWrapper.SwigDelegateUpdateTrackTriggerCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateTrackTriggerCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005F0 RID: 1520
	private HandleRef swigCPtr;

	// Token: 0x040005F1 RID: 1521
	protected static UpdateTrackTriggerCompleteDelegateWrapper selfInstance;

	// Token: 0x040005F2 RID: 1522
	private UpdateTrackTriggerCompleteDelegateWrapper.SwigDelegateUpdateTrackTriggerCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005F3 RID: 1523
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003EB RID: 1003
	// (Invoke) Token: 0x06004929 RID: 18729
	public delegate void SwigDelegateUpdateTrackTriggerCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
