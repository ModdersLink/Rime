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
	/// DiceStateCoreListenerEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceStateCoreListenerEntityData :
		IEntityData
	{
		/// <remarks>
		/// State: 'DiceStateCoreStateRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { StateKey: 0, MachineKey: 0 } in Glacier.<br/>
		/// </remarks>
		IDiceStateCoreStateRef State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateProperties: '_type_0x17c95816[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0x17c95816> StateProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Glacier.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
