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
	/// SoldierCustomizationGameplayAsset, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface ISoldierCustomizationGameplayAsset :
		IControllableCustomizationGameplayAsset
	{
		/// <remarks>
		/// AIAgentDefinition: 'AIAgentDefinition' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IAIAgentDefinition? AIAgentDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportedSoldierLoadoutType: 'SupportedSoldierLoadoutType' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		SupportedSoldierLoadoutType SupportedSoldierLoadoutType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
