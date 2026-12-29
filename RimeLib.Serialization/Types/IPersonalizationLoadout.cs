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
	/// PersonalizationLoadout, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IPersonalizationLoadout :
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
		/// PaintJob: 'PersonalizationLoadoutPaintJob' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { PatternRegions: null, PaintJob: null, PaintJobId: "00000000-0000-0000-0000-000000000000" } in Morrison.<br/>
		/// </remarks>
		IPersonalizationLoadoutPaintJob PaintJob
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Decal: 'PersonalizationLoadoutDecal' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Decal: null, DecalId: "00000000-0000-0000-0000-000000000000" } in Morrison.<br/>
		/// </remarks>
		IPersonalizationLoadoutDecal Decal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WearData: 'PersonalizationLoadoutWearData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Wear: null, WearId: "00000000-0000-0000-0000-000000000000" } in Morrison.<br/>
		/// </remarks>
		IPersonalizationLoadoutWearData WearData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersonalizationData: 'PersonalizationData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IPersonalizationData? PersonalizationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersonalizationDataId: 'Guid' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Morrison.<br/>
		/// </remarks>
		Guid PersonalizationDataId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadoutName: 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { StringId: 0 } in Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference LoadoutName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
