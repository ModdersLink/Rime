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
	/// VanityUnlockAsset, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IVanityUnlockAsset :
		IVisualUnlockAsset
	{
		/// <remarks>
		/// ModifierData: 'VanityModifierData' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { ReputationModifier: 1.0, StatEventModifier: 1.0, StatEvents: null } in Havana.<br/>
		/// </remarks>
		IVanityModifierData ModifierData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
