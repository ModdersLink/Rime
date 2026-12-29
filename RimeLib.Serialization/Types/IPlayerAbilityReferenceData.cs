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
	/// PlayerAbilityReferenceData, declared in Casablanca, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Walrus.<br/>
	/// </remarks>
	public interface IPlayerAbilityReferenceData :
		ILogicReferenceObjectData
	{
		/// <remarks>
		/// AutoCreatePlayerAbilities: 'PlayerAbilityAsset[]' in Casablanca, Walrus.<br/>
		/// Flags: none in Casablanca, Walrus.<br/>
		/// </remarks>
		IList<IPlayerAbilityAsset?> AutoCreatePlayerAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoCreateAbilities: 'Boolean' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: false in Casablanca, Walrus.<br/>
		/// </remarks>
		bool AutoCreateAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
