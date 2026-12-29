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
	/// EcsBackgroundData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IEcsBackgroundData :
		IEcsBaseData
	{
		/// <remarks>
		/// ShapeData: 'EcsBackgroundShapeData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { BgColorName: "", BgAlphaName: "" } in FC26.<br/>
		/// </remarks>
		IEcsBackgroundShapeData ShapeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureData: 'EcsBackgroundTextureData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { TextureAssetName: "" } in FC26.<br/>
		/// </remarks>
		IEcsBackgroundTextureData TextureData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTexture: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool UseTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
