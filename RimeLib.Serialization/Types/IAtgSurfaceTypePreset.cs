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
	/// AtgSurfaceTypePreset, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IAtgSurfaceTypePreset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SurfaceCoeff: 'AtgTextureAssetSwizzled' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAtgTextureAssetSwizzled? SurfaceCoeff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceTypeName: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string SurfaceTypeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceNormal: 'AtgTextureAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAtgTextureAsset? SurfaceNormal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceTypeId: 'AtgSurfaceTypeId' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAtgSurfaceTypeId? SurfaceTypeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceHeight: 'AtgTextureAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAtgTextureAsset? SurfaceHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceNormalHeightTiling: 'CraniumTilingParameters' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { TilingOffset: { x: 0.0, y: 0.0 }, TilingScale: { x: -2370399488.0, y: 1.0 }, TilingEnabled: false } in FC26.<br/>
		/// </remarks>
		ICraniumTilingParameters SurfaceNormalHeightTiling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceCoeffTiling: 'CraniumTilingParameters' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { TilingOffset: { x: 0.0, y: 0.0 }, TilingScale: { x: 1.0, y: 1.0 }, TilingEnabled: false } in FC26.<br/>
		/// </remarks>
		ICraniumTilingParameters SurfaceCoeffTiling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceTypeEncoding: 'AtgSurfaceTypeEncoding' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { EncodedValue: 0 } in FC26.<br/>
		/// </remarks>
		IAtgSurfaceTypeEncoding SurfaceTypeEncoding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
