///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// EcsAttachmentComponent, declared in Kingston, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston, Talladega.<br/>
	/// </remarks>
	public interface IEcsAttachmentComponent :
		IEcsComponent
	{
		/// <remarks>
		/// ParentHandle: 'EcsEntityHandle' in Kingston, Talladega.<br/>
		/// Flags: Blittable in Kingston, Talladega.<br/>
		/// Default: { State: 0 } in Kingston, Talladega.<br/>
		/// </remarks>
		IEcsEntityHandle ParentHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachmentIndex: 'UInt32' in Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: 4294967295 in Kingston, Talladega.<br/>
		/// </remarks>
		uint AttachmentIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
