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
	/// TextureCompositeEntityData, declared in FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface ITextureCompositeEntityData :
		IGeneratedTextureEntityAbstractData
	{
		/// <summary>
		/// The type of TextureCompositeEntityData.InputMask, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureBaseAsset?: 'TextureBaseAsset' from FC25, FC26, Madden25, Madden26.<br/>
		/// ITextureAsset?: 'TextureAsset' from Talladega.<br/>
		/// </remarks>
		public union InputMaskUnion(ITextureBaseAsset?, ITextureAsset?);

		/// <remarks>
		/// CompositorParameters: 'TextureCompositeInputParameter[]' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<ITextureCompositeInputParameter> CompositorParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputMask: 'TextureBaseAsset' in FC25, FC26, Madden25, Madden26, 'TextureAsset' in Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		InputMaskUnion InputMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureStringId: 'CString' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Madden26.<br/>
		/// Default: "" in Madden25.<br/>
		/// </remarks>
		string TextureStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UncompressedFormat: 'RenderFormat' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		RenderFormat UncompressedFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureId: 'Int32' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		int TextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreBaseAlpha: 'Boolean' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		bool IgnoreBaseAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
