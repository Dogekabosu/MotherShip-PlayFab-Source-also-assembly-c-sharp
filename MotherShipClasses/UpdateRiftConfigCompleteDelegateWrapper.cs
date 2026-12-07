using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020002A5 RID: 677
public class UpdateRiftConfigCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06004149 RID: 16713 RVA: 0x0006AF73 File Offset: 0x00069173
	internal UpdateRiftConfigCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateRiftConfigCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600414A RID: 16714 RVA: 0x0006AF8F File Offset: 0x0006918F
	internal static HandleRef getCPtr(UpdateRiftConfigCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600414B RID: 16715 RVA: 0x0006AFA6 File Offset: 0x000691A6
	internal static HandleRef swigRelease(UpdateRiftConfigCompleteDelegateWrapper obj)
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

	// Token: 0x0600414C RID: 16716 RVA: 0x0006AFE0 File Offset: 0x000691E0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateRiftConfigCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600414D RID: 16717 RVA: 0x0006B060 File Offset: 0x00069260
	public UpdateRiftConfigCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateRiftConfigCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600414E RID: 16718 RVA: 0x0006B081 File Offset: 0x00069281
	private void SwigDirectorConnect()
	{
		UpdateRiftConfigCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateRiftConfigCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateRiftConfigCompleteDelegateWrapper.SwigDelegateUpdateRiftConfigCompleteDelegateWrapper_0(UpdateRiftConfigCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateRiftConfigCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600414F RID: 16719 RVA: 0x0006B0C0 File Offset: 0x000692C0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateRiftConfigCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06004150 RID: 16720 RVA: 0x0006B18D File Offset: 0x0006938D
	[MonoPInvokeCallback(typeof(UpdateRiftConfigCompleteDelegateWrapper.SwigDelegateUpdateRiftConfigCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateRiftConfigCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005D9 RID: 1497
	private HandleRef swigCPtr;

	// Token: 0x040005DA RID: 1498
	protected static UpdateRiftConfigCompleteDelegateWrapper selfInstance;

	// Token: 0x040005DB RID: 1499
	private UpdateRiftConfigCompleteDelegateWrapper.SwigDelegateUpdateRiftConfigCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005DC RID: 1500
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003E7 RID: 999
	// (Invoke) Token: 0x06004919 RID: 18713
	public delegate void SwigDelegateUpdateRiftConfigCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
