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
	/// PersonalizationData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IPersonalizationData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ShaderGraphInputs: 'PersonalizationGraphInputs' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Vec3Params: null, TextureParams: null, Int2Params: null, FloatParams: null, Vec4Params: null, IntParams: null } in Morrison.<br/>
		/// </remarks>
		IPersonalizationGraphInputs ShaderGraphInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PaintJobs: 'PersonalizationPaintJob[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPersonalizationPaintJob?> PaintJobs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalLibraries: 'PersonalizationDecalLibrary[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPersonalizationDecalLibrary?> DecalLibraries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerBanners: 'PlayerBannerList' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IPlayerBannerList? PlayerBanners
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MetalLibraries: 'PersonalizationMetalPlatingLibrary[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPersonalizationMetalPlatingLibrary?> MetalLibraries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialLibraries: 'PersonalizationMaterialLibrary[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPersonalizationMaterialLibrary?> MaterialLibraries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WearOptionLibraries: 'PersonalizationWearOptionsLibrary[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPersonalizationWearOptionsLibrary?> WearOptionLibraries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightData: 'PersonalizationDataLight' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IPersonalizationDataLight? LightData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'Guid' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Morrison.<br/>
		/// </remarks>
		Guid Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledForShip: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool EnabledForShip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
