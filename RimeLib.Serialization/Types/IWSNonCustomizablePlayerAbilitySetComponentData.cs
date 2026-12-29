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
	/// WSNonCustomizablePlayerAbilitySetComponentData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IWSNonCustomizablePlayerAbilitySetComponentData :
		INonCustomizablePlayerAbilitySetComponentData
	{
		/// <remarks>
		/// NonCustomizableGameplayAsset: 'WSControllableCustomizationGameplayAsset' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IWSControllableCustomizationGameplayAsset? NonCustomizableGameplayAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnerType: 'WSKitSpawnerType' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 1 in Walrus.<br/>
		/// </remarks>
		WSKitSpawnerType SpawnerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
