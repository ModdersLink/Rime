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
	/// PlayerMessagesListenerEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IPlayerMessagesListenerEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of PlayerMessagesListenerEntityData.OnPlayerDamagedDelegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0x5ff8069f: '_type_0x5ff8069f' from Glacier.<br/>
		/// _type_0x9add437b: '_type_0x9add437b' from Kingston.<br/>
		/// </remarks>
		public union OnPlayerDamagedDelegateUnion(_type_0x5ff8069f, _type_0x9add437b);

		/// <summary>
		/// The type of PlayerMessagesListenerEntityData.OnPlayerAssistDelegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0xdf1915e3: '_type_0xdf1915e3' from Glacier.<br/>
		/// _type_0x236e3178: '_type_0x236e3178' from Kingston.<br/>
		/// </remarks>
		public union OnPlayerAssistDelegateUnion(_type_0xdf1915e3, _type_0x236e3178);

		/// <remarks>
		/// _field_0x40551799: '_type_0x7969cd6d' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		_type_0x7969cd6d _field_0x40551799
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnPlayerKilledDelegate: 'PlayerKilledListenerDelegate' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		PlayerKilledListenerDelegate OnPlayerKilledDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnPlayerDamagedDelegate: '_type_0x5ff8069f' in Glacier, '_type_0x9add437b' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		OnPlayerDamagedDelegateUnion OnPlayerDamagedDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnPlayerAssistDelegate: '_type_0xdf1915e3' in Glacier, '_type_0x236e3178' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		OnPlayerAssistDelegateUnion OnPlayerAssistDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x50165011: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x50165011
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
