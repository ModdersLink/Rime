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
	/// FaceAnimationWaveMappings, declared in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IFaceAnimationWaveMappings :
		IDataContainer
	{
		/// <remarks>
		/// AntAsset: 'AntRef' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, none in MOHW, Venice, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef AntAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnStartedTalking: 'AntRef' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, none in MOHW, Venice, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef OnStartedTalking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mappings: 'FaceAnimationWaveMapping[]' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IFaceAnimationWaveMapping> Mappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnInterruptedTalking: 'AntRef' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana.<br/>
		/// </remarks>
		IAntRef OnInterruptedTalking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
