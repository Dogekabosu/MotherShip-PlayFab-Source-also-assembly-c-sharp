using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000053 RID: 83
public class CreateProgressionTrackBindingsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000465 RID: 1125 RVA: 0x0000E986 File Offset: 0x0000CB86
	internal CreateProgressionTrackBindingsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateProgressionTrackBindingsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000466 RID: 1126 RVA: 0x0000E9A2 File Offset: 0x0000CBA2
	internal static HandleRef getCPtr(CreateProgressionTrackBindingsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000467 RID: 1127 RVA: 0x0000E9B9 File Offset: 0x0000CBB9
	internal static HandleRef swigRelease(CreateProgressionTrackBindingsCompleteDelegateWrapper obj)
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

	// Token: 0x06000468 RID: 1128 RVA: 0x0000E9F0 File Offset: 0x0000CBF0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateProgressionTrackBindingsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000469 RID: 1129 RVA: 0x0000EA70 File Offset: 0x0000CC70
	public CreateProgressionTrackBindingsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateProgressionTrackBindingsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600046A RID: 1130 RVA: 0x0000EA91 File Offset: 0x0000CC91
	private void SwigDirectorConnect()
	{
		CreateProgressionTrackBindingsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateProgressionTrackBindingsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateProgressionTrackBindingsCompleteDelegateWrapper.SwigDelegateCreateProgressionTrackBindingsCompleteDelegateWrapper_0(CreateProgressionTrackBindingsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateProgressionTrackBindingsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600046B RID: 1131 RVA: 0x0000EAD0 File Offset: 0x0000CCD0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateProgressionTrackBindingsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600046C RID: 1132 RVA: 0x0000EB9D File Offset: 0x0000CD9D
	[MonoPInvokeCallback(typeof(CreateProgressionTrackBindingsCompleteDelegateWrapper.SwigDelegateCreateProgressionTrackBindingsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateProgressionTrackBindingsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040000D7 RID: 215
	private HandleRef swigCPtr;

	// Token: 0x040000D8 RID: 216
	protected static CreateProgressionTrackBindingsCompleteDelegateWrapper selfInstance;

	// Token: 0x040000D9 RID: 217
	private CreateProgressionTrackBindingsCompleteDelegateWrapper.SwigDelegateCreateProgressionTrackBindingsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040000DA RID: 218
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000316 RID: 790
	// (Invoke) Token: 0x06004558 RID: 17752
	public delegate void SwigDelegateCreateProgressionTrackBindingsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
