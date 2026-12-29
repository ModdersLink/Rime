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
	/// RoomEngramInfo, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond.<br/>
	/// </remarks>
	public interface IRoomEngramInfo
	{
		/// <remarks>
		/// AnchorTag: 'UInt64' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		ulong AnchorTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoomsTags: 'RoomTag[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IRoomTag> RoomsTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
