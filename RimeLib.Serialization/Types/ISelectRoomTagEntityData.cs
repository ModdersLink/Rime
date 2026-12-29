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
	/// SelectRoomTagEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ISelectRoomTagEntityData :
		ISelectEasyTagEntityBaseData
	{
		/// <remarks>
		/// InValue: 'RoomTag' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Name: "", Hash: 0 } in Beyond.<br/>
		/// </remarks>
		IRoomTag InValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EasyTags: 'RoomTagList' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Tags: null } in Beyond.<br/>
		/// </remarks>
		IRoomTagList EasyTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
