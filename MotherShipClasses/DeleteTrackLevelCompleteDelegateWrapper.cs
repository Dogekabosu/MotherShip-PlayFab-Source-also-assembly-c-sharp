using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000094 RID: 148
public class DeleteTrackLevelCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000715 RID: 1813 RVA: 0x00017010 File Offset: 0x00015210
	internal DeleteTrackLevelCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteTrackLevelCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000716 RID: 1814 RVA: 0x0001702C File Offset: 0x0001522C
	internal static HandleRef getCPtr(DeleteTrackLevelCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000717 RID: 1815 RVA: 0x00017043 File Offset: 0x00015243
	internal static HandleRef swigRelease(DeleteTrackLevelCompleteDelegateWrapper obj)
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

	// Token: 0x06000718 RID: 1816 RVA: 0x0001707C File Offset: 0x0001527C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteTrackLevelCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x000170FC File Offset: 0x000152FC
	public DeleteTrackLevelCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteTrackLevelCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x0001711D File Offset: 0x0001531D
	private void SwigDirectorConnect()
	{
		DeleteTrackLevelCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteTrackLevelCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteTrackLevelCompleteDelegateWrapper.SwigDelegateDeleteTrackLevelCompleteDelegateWrapper_0(DeleteTrackLevelCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteTrackLevelCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600071B RID: 1819 RVA: 0x0001715C File Offset: 0x0001535C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteTrackLevelCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600071C RID: 1820 RVA: 0x00017229 File Offset: 0x00015429
	[MonoPInvokeCallback(typeof(DeleteTrackLevelCompleteDelegateWrapper.SwigDelegateDeleteTrackLevelCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteTrackLevelCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000164 RID: 356
	private HandleRef swigCPtr;

	// Token: 0x04000165 RID: 357
	protected static DeleteTrackLevelCompleteDelegateWrapper selfInstance;

	// Token: 0x04000166 RID: 358
	private DeleteTrackLevelCompleteDelegateWrapper.SwigDelegateDeleteTrackLevelCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000167 RID: 359
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200032F RID: 815
	// (Invoke) Token: 0x060045BC RID: 17852
	public delegate void SwigDelegateDeleteTrackLevelCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
