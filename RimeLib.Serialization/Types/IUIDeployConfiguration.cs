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
	/// UIDeployConfiguration, declared in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, ValueType in Havana, PVZGW1, Warsaw, Blittable | ValueType in Tunguska.<br/>
	/// </remarks>
	public interface IUIDeployConfiguration
	{
		/// <remarks>
		/// NonimportanceAlpha: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.3 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float NonimportanceAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnLabelFont: 'UIElementFontStyle' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? SpawnLabelFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
