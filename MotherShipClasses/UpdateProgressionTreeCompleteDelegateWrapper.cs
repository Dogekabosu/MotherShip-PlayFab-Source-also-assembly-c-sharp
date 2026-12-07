using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200029D RID: 669
public class UpdateProgressionTreeCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060040F2 RID: 16626 RVA: 0x00069E91 File Offset: 0x00068091
	internal UpdateProgressionTreeCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateProgressionTreeCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060040F3 RID: 16627 RVA: 0x00069EAD File Offset: 0x000680AD
	internal static HandleRef getCPtr(UpdateProgressionTreeCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060040F4 RID: 16628 RVA: 0x00069EC4 File Offset: 0x000680C4
	internal static HandleRef swigRelease(UpdateProgressionTreeCompleteDelegateWrapper obj)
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

	// Token: 0x060040F5 RID: 16629 RVA: 0x00069EFC File Offset: 0x000680FC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateProgressionTreeCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060040F6 RID: 16630 RVA: 0x00069F7C File Offset: 0x0006817C
	public UpdateProgressionTreeCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateProgressionTreeCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060040F7 RID: 16631 RVA: 0x00069F9D File Offset: 0x0006819D
	private void SwigDirectorConnect()
	{
		UpdateProgressionTreeCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateProgressionTreeCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateProgressionTreeCompleteDelegateWrapper.SwigDelegateUpdateProgressionTreeCompleteDelegateWrapper_0(UpdateProgressionTreeCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateProgressionTreeCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060040F8 RID: 16632 RVA: 0x00069FDC File Offset: 0x000681DC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateProgressionTreeCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060040F9 RID: 16633 RVA: 0x0006A0A9 File Offset: 0x000682A9
	[MonoPInvokeCallback(typeof(UpdateProgressionTreeCompleteDelegateWrapper.SwigDelegateUpdateProgressionTreeCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateProgressionTreeCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005C8 RID: 1480
	private HandleRef swigCPtr;

	// Token: 0x040005C9 RID: 1481
	protected static UpdateProgressionTreeCompleteDelegateWrapper selfInstance;

	// Token: 0x040005CA RID: 1482
	private UpdateProgressionTreeCompleteDelegateWrapper.SwigDelegateUpdateProgressionTreeCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005CB RID: 1483
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003E4 RID: 996
	// (Invoke) Token: 0x0600490D RID: 18701
	public delegate void SwigDelegateUpdateProgressionTreeCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
