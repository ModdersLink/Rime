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
	/// PersonalizationLoadoutNet, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IPersonalizationLoadoutNet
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
		/// PaintJob: 'PersonalizationLoadoutPaintJobNet' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { PatternRegions: null, PaintJobId: "00000000-0000-0000-0000-000000000000" } in Morrison.<br/>
		/// </remarks>
		IPersonalizationLoadoutPaintJobNet PaintJob
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalId: 'Guid' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Morrison.<br/>
		/// </remarks>
		Guid DecalId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WearId: 'Guid' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Morrison.<br/>
		/// </remarks>
		Guid WearId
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
	}
}
