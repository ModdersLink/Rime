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
	/// KillSwitchEntityData, declared in Casablanca, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Whiteshark.<br/>
	/// </remarks>
	public interface IKillSwitchEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of KillSwitchEntityData.KillSwitch, which differs between games.
		/// </summary>
		/// <remarks>
		/// IKillSwitchNode?: 'KillSwitchNode' from Casablanca.<br/>
		/// string: 'CString' from Whiteshark.<br/>
		/// </remarks>
		public union KillSwitchUnion(IKillSwitchNode?, string);

		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Whiteshark.<br/>
		/// Default: 2 in Casablanca, 0 in Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillSwitch: 'KillSwitchNode' in Casablanca, 'CString' in Whiteshark.<br/>
		/// Flags: none in Casablanca, LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		KillSwitchUnion KillSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputPropertyHash: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		int OutputPropertyHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
