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
	/// MECSMAction_ApplyDamageResistance, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_ApplyDamageResistance :
		IBWCSMAction
	{
		/// <remarks>
		/// ResistanceInfo: 'DamageResistance' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DamageType: null, Resistance: null, AngleProvider: null } in Contact.<br/>
		/// </remarks>
		IDamageResistance ResistanceInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntityProvider: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? EntityProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
