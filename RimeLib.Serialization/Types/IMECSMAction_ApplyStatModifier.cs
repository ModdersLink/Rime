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
	/// MECSMAction_ApplyStatModifier, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_ApplyStatModifier :
		IMECSMAction
	{
		/// <remarks>
		/// Entity: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stat: 'BWStatAggragationElement' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { StatLookup: { StatReference: null, AggregatedStatKey: "" }, StatValue: null } in Contact.<br/>
		/// </remarks>
		IBWStatAggragationElement Stat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
