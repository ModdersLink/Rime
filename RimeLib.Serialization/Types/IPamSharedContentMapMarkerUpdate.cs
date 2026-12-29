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
	/// PamSharedContentMapMarkerUpdate, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Pamplona.<br/>
	/// </remarks>
	public interface IPamSharedContentMapMarkerUpdate
	{
		/// <remarks>
		/// ContentId: 'PamSharedContentId' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Data1: 0, Data2: 0, UserId: 0 } in Pamplona.<br/>
		/// </remarks>
		IPamSharedContentId ContentId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blocked: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: false in Pamplona.<br/>
		/// </remarks>
		bool Blocked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
