using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020002AE RID: 686
public class UpdateTrackLevelCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060041A2 RID: 16802 RVA: 0x0006C190 File Offset: 0x0006A390
	internal UpdateTrackLevelCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateTrackLevelCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060041A3 RID: 16803 RVA: 0x0006C1AC File Offset: 0x0006A3AC
	internal static HandleRef getCPtr(UpdateTrackLevelCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060041A4 RID: 16804 RVA: 0x0006C1C3 File Offset: 0x0006A3C3
	internal static HandleRef swigRelease(UpdateTrackLevelCompleteDelegateWrapper obj)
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

	// Token: 0x060041A5 RID: 16805 RVA: 0x0006C1FC File Offset: 0x0006A3FC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateTrackLevelCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060041A6 RID: 16806 RVA: 0x0006C27C File Offset: 0x0006A47C
	public UpdateTrackLevelCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateTrackLevelCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060041A7 RID: 16807 RVA: 0x0006C29D File Offset: 0x0006A49D
	private void SwigDirectorConnect()
	{
		UpdateTrackLevelCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateTrackLevelCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateTrackLevelCompleteDelegateWrapper.SwigDelegateUpdateTrackLevelCompleteDelegateWrapper_0(UpdateTrackLevelCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateTrackLevelCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060041A8 RID: 16808 RVA: 0x0006C2DC File Offset: 0x0006A4DC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateTrackLevelCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060041A9 RID: 16809 RVA: 0x0006C3A9 File Offset: 0x0006A5A9
	[MonoPInvokeCallback(typeof(UpdateTrackLevelCompleteDelegateWrapper.SwigDelegateUpdateTrackLevelCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateTrackLevelCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005EB RID: 1515
	private HandleRef swigCPtr;

	// Token: 0x040005EC RID: 1516
	protected static UpdateTrackLevelCompleteDelegateWrapper selfInstance;

	// Token: 0x040005ED RID: 1517
	private UpdateTrackLevelCompleteDelegateWrapper.SwigDelegateUpdateTrackLevelCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005EE RID: 1518
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003EA RID: 1002
	// (Invoke) Token: 0x06004925 RID: 18725
	public delegate void SwigDelegateUpdateTrackLevelCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
