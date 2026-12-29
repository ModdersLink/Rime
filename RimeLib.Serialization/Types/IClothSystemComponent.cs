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
	/// ClothSystemComponent, declared in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IClothSystemComponent :
		ISubWorldDataComponent
	{
		/// <remarks>
		/// ActivationRadius: 'QualityScalableFloat' in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { Low: 250.0, Medium: 250.0, High: 250.0, Ultra: 250.0, Cinematic: 250.0 } in Casablanca, { Low: 250.0, Medium: 250.0, High: 250.0, Ultra: 250.0 } in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IQualityScalableFloat ActivationRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VertexBuffersSize: 'QualityScalableInt' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IQualityScalableInt VertexBuffersSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
