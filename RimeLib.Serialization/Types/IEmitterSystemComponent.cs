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
	/// EmitterSystemComponent, declared in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IEmitterSystemComponent :
		ISubWorldDataComponent
	{
		/// <summary>
		/// The type of EmitterSystemComponent.ExclusionVolumes, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEmitterExclusionVolumesBaseAsset?: 'EmitterExclusionVolumesBaseAsset' from Contact, Incom, Walrus.<br/>
		/// IList&lt;IEmitterExclusionVolume&gt;: 'EmitterExclusionVolume[]' from DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		public union ExclusionVolumesUnion(IEmitterExclusionVolumesBaseAsset?, IList<IEmitterExclusionVolume>);

		/// <remarks>
		/// dummy: 'UInt32' in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		uint dummy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusionVolumes: 'EmitterExclusionVolumesBaseAsset' in Contact, Incom, Walrus, 'EmitterExclusionVolume[]' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: none in Contact, DAI, Havana, Incom, Jupiter, PVZGW1, Walrus, Warsaw.<br/>
		/// </remarks>
		ExclusionVolumesUnion ExclusionVolumes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusionVolumesCount: 'UInt32' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: 0 in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		uint ExclusionVolumesCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusionVolumeBoundingSpheres: 'EmitterExclusionVolumeBoundingSphereSoA[]' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IList<IEmitterExclusionVolumeBoundingSphereSoA> ExclusionVolumeBoundingSpheres
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UVDistortionAtlasTexture: 'TextureAsset' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		ITextureAsset? UVDistortionAtlasTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UVDistortionAtlasInfos: 'EmitterTextureAtlasInfo[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IEmitterTextureAtlasInfo> UVDistortionAtlasInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DummySoRetailDoesntBreakWithAZeroSizeArray: 'Int32' in PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		int DummySoRetailDoesntBreakWithAZeroSizeArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TagList: 'EmitterTagList' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IEmitterTagList? TagList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
