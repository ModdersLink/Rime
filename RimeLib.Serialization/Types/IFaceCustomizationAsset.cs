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
	/// FaceCustomizationAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IFaceCustomizationAsset :
		IAsset
	{
		/// <remarks>
		/// FaceCustomizationData: 'FaceCustomizationData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { BlendData: null, VectorData: null, TextureData: null, VoiceData: null, ShapeData: null, PresetData: null, StyleData: null, PresetIcon: null, Version: 2 } in DAI.<br/>
		/// </remarks>
		IFaceCustomizationData FaceCustomizationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
