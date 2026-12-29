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
	/// UIMinimapIconTextureState, declared in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIMinimapIconTextureState
	{
		/// <remarks>
		/// Mode: 'UIIconMode' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		UIIconMode Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// State: 'UIIconState' in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, none in Venice.<br/>
		/// Default: 12 in Casablanca, Kingston, 0 in DAI, Havana, PVZGW1, PVZGW2, Venice, Warsaw, 13 in Tunguska.<br/>
		/// </remarks>
		UIIconState State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrameRate: 'Float32' in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: 30.0 in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float FrameRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureInfos: 'UIMinimapIconUv[]' in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IUIMinimapIconUv> TextureInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldRotate: 'Boolean' in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool ShouldRotate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MayColorize: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool MayColorize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
