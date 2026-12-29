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
	/// UIInputPresentationDefinition, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IUIInputPresentationDefinition
	{
		/// <remarks>
		/// Texture: 'TextureBaseAsset' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		ITextureBaseAsset? Texture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Text: 'CString' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: "" in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string Text
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureReference: 'UITextureReference' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { Texture: "" } in Genesis.<br/>
		/// </remarks>
		IUITextureReference TextureReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string TextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
