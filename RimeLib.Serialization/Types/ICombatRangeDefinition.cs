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
	/// CombatRangeDefinition, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface ICombatRangeDefinition
	{
		/// <remarks>
		/// Condition: 'BoolProvider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Data: 'CombatRangeData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MaxRange: 30.0, MinRange: 0.0, IdealRange: 15.0 } in Glacier.<br/>
		/// </remarks>
		ICombatRangeData Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
