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
	/// UIInputDisplayMetadata, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IUIInputDisplayMetadata :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// UnmappedPresentation: 'UIInputPresentationDefinition' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// Default: { Texture: null, Text: "" } in Excalibur, Roboto.<br/>
		/// </remarks>
		IUIInputPresentationDefinition UnmappedPresentation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenericTexture: 'TextureBaseAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ITextureBaseAsset? GenericTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Definitions: 'UIInputDisplayDefinition[]' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IList<IUIInputDisplayDefinition> Definitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PairOverrides: 'UIInputDisplayPairOverride[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IUIInputDisplayPairOverride> PairOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
