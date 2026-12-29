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
	/// BFExecutePlayerEventDelegateEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFExecutePlayerEventDelegateEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of BFExecutePlayerEventDelegateEntityData.DoublePlayerEventDelegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0xd1948102: '_type_0xd1948102' from Glacier.<br/>
		/// _type_0x95bfd263: '_type_0x95bfd263' from Kingston.<br/>
		/// </remarks>
		public union DoublePlayerEventDelegateUnion(_type_0xd1948102, _type_0x95bfd263);

		/// <remarks>
		/// DoublePlayerEventDelegate: '_type_0xd1948102' in Glacier, '_type_0x95bfd263' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		DoublePlayerEventDelegateUnion DoublePlayerEventDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerEventDelegate: 'BFPlayerDelegate' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		BFPlayerDelegate PlayerEventDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1 in Glacier, Kingston.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
