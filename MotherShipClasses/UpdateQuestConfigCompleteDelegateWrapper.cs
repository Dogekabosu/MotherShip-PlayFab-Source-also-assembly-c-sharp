using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020002A1 RID: 673
public class UpdateQuestConfigCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06004120 RID: 16672 RVA: 0x0006A7B7 File Offset: 0x000689B7
	internal UpdateQuestConfigCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateQuestConfigCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004121 RID: 16673 RVA: 0x0006A7D3 File Offset: 0x000689D3
	internal static HandleRef getCPtr(UpdateQuestConfigCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004122 RID: 16674 RVA: 0x0006A7EA File Offset: 0x000689EA
	internal static HandleRef swigRelease(UpdateQuestConfigCompleteDelegateWrapper obj)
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

	// Token: 0x06004123 RID: 16675 RVA: 0x0006A824 File Offset: 0x00068A24
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateQuestConfigCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004124 RID: 16676 RVA: 0x0006A8A4 File Offset: 0x00068AA4
	public UpdateQuestConfigCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateQuestConfigCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06004125 RID: 16677 RVA: 0x0006A8C5 File Offset: 0x00068AC5
	private void SwigDirectorConnect()
	{
		UpdateQuestConfigCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateQuestConfigCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateQuestConfigCompleteDelegateWrapper.SwigDelegateUpdateQuestConfigCompleteDelegateWrapper_0(UpdateQuestConfigCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateQuestConfigCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06004126 RID: 16678 RVA: 0x0006A904 File Offset: 0x00068B04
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateQuestConfigCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06004127 RID: 16679 RVA: 0x0006A9D1 File Offset: 0x00068BD1
	[MonoPInvokeCallback(typeof(UpdateQuestConfigCompleteDelegateWrapper.SwigDelegateUpdateQuestConfigCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateQuestConfigCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005D2 RID: 1490
	private HandleRef swigCPtr;

	// Token: 0x040005D3 RID: 1491
	protected static UpdateQuestConfigCompleteDelegateWrapper selfInstance;

	// Token: 0x040005D4 RID: 1492
	private UpdateQuestConfigCompleteDelegateWrapper.SwigDelegateUpdateQuestConfigCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005D5 RID: 1493
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003E6 RID: 998
	// (Invoke) Token: 0x06004915 RID: 18709
	public delegate void SwigDelegateUpdateQuestConfigCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
