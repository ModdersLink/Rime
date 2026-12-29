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
	/// PersonalizationSkin, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IPersonalizationSkin
	{
		/// <remarks>
		/// Loadout: 'PersonalizationLoadoutNet' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ShaderGraphInputs: { Vec3Params: null, TextureParams: null, Int2Params: null, FloatParams: null, Vec4Params: null, IntParams: null }, PaintJob: { PatternRegions: null, PaintJobId: "00000000-0000-0000-0000-000000000000" }, DecalId: "00000000-0000-0000-0000-000000000000", WearId: "00000000-0000-0000-0000-000000000000", PersonalizationDataId: "00000000-0000-0000-0000-000000000000" } in Morrison.<br/>
		/// </remarks>
		IPersonalizationLoadoutNet Loadout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinId: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string SkinId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
