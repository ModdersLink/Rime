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
	/// AIPlayerAbilityOverrideEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IAIPlayerAbilityOverrideEntityData :
		IEntityData
	{
		/// <remarks>
		/// SlotOverrides: 'AIAbilityOverrideSlot[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IAIAbilityOverrideSlot> SlotOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalAbilities: 'AIAbilityOverride[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IAIAbilityOverride> AdditionalAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
