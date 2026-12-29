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
	/// AbilityRequirementPair, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IAbilityRequirementPair
	{
		/// <remarks>
		/// Requirements: 'AbilityRequirements' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { StatRequirements: null, ValidCharacterArchetypes: null, MinLevel: 0 } in Morrison.<br/>
		/// </remarks>
		IAbilityRequirements Requirements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityItemDataId: 'UInt64' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		ulong AbilityItemDataId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
