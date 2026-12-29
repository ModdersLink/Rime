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
	/// RasterizedTextEntityData, declared in FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IRasterizedTextEntityData :
		IGeneratedTextureEntityAbstractData
	{
		/// <remarks>
		/// Text: 'CString' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in Madden25, Talladega.<br/>
		/// </remarks>
		string Text
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Font: 'TrueTypeFontAsset' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		ITrueTypeFontAsset? Font
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureFormat: 'RasterizedTextureFormat' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Madden25, Talladega.<br/>
		/// </remarks>
		RasterizedTextureFormat TextureFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontId: 'Int32' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Madden25, Talladega.<br/>
		/// </remarks>
		int FontId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutlineWidth: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		int OutlineWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
