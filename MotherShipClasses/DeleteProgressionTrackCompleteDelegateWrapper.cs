using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000085 RID: 133
public class DeleteProgressionTrackCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000680 RID: 1664 RVA: 0x000151F3 File Offset: 0x000133F3
	internal DeleteProgressionTrackCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteProgressionTrackCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000681 RID: 1665 RVA: 0x0001520F File Offset: 0x0001340F
	internal static HandleRef getCPtr(DeleteProgressionTrackCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000682 RID: 1666 RVA: 0x00015226 File Offset: 0x00013426
	internal static HandleRef swigRelease(DeleteProgressionTrackCompleteDelegateWrapper obj)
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

	// Token: 0x06000683 RID: 1667 RVA: 0x00015260 File Offset: 0x00013460
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteProgressionTrackCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000684 RID: 1668 RVA: 0x000152E0 File Offset: 0x000134E0
	public DeleteProgressionTrackCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteProgressionTrackCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000685 RID: 1669 RVA: 0x00015301 File Offset: 0x00013501
	private void SwigDirectorConnect()
	{
		DeleteProgressionTrackCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteProgressionTrackCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteProgressionTrackCompleteDelegateWrapper.SwigDelegateDeleteProgressionTrackCompleteDelegateWrapper_0(DeleteProgressionTrackCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteProgressionTrackCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000686 RID: 1670 RVA: 0x00015340 File Offset: 0x00013540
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteProgressionTrackCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x0001540D File Offset: 0x0001360D
	[MonoPInvokeCallback(typeof(DeleteProgressionTrackCompleteDelegateWrapper.SwigDelegateDeleteProgressionTrackCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteProgressionTrackCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000143 RID: 323
	private HandleRef swigCPtr;

	// Token: 0x04000144 RID: 324
	protected static DeleteProgressionTrackCompleteDelegateWrapper selfInstance;

	// Token: 0x04000145 RID: 325
	private DeleteProgressionTrackCompleteDelegateWrapper.SwigDelegateDeleteProgressionTrackCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000146 RID: 326
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000329 RID: 809
	// (Invoke) Token: 0x060045A4 RID: 17828
	public delegate void SwigDelegateDeleteProgressionTrackCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
