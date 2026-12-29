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
	/// UIAxesButtonTexture, declared in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, Blittable | Homogeneous | ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IUIAxesButtonTexture
	{
		/// <remarks>
		/// Axis: 'InputDeviceAxes' in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// </remarks>
		InputDeviceAxes Axis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AtlasInfo: 'UITextureAtlasInfo' in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, PVZGW3, Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { MinUv: { x: 0.0, y: 0.0 }, MaxUv: { x: 0.0, y: 0.0 } } in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUITextureAtlasInfo AtlasInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeviceType: 'InputConceptDeviceType' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 2 in PVZGW3.<br/>
		/// </remarks>
		InputConceptDeviceType DeviceType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
