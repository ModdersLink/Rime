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
	/// WorldAnchorSearchTypeInRoom, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IWorldAnchorSearchTypeInRoom :
		IWorldAnchorSearchTypeOrdered
	{
		/// <remarks>
		/// WorldAnchorSubSearchType: 'WorldAnchorSearchTypeBase' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IWorldAnchorSearchTypeBase? WorldAnchorSubSearchType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoomWorldAnchorTag: 'UInt64' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		ulong RoomWorldAnchorTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Room: 'WorldAnchorSearchTypeInRoomEnum' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		WorldAnchorSearchTypeInRoomEnum Room
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
