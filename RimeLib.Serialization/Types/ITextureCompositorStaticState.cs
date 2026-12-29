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
	/// TextureCompositorStaticState, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface ITextureCompositorStaticState
	{
		/// <summary>
		/// The type of TextureCompositorStaticState.TargetTextures, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ITextureCompositorTargetTexture&gt;: 'TextureCompositorTargetTexture[]' from Dingo, Dingo_1.0.32.5.<br/>
		/// IList&lt;ITextureResourceHandle&gt;: 'TextureResourceHandle[]' from FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union TargetTexturesUnion(IList<ITextureCompositorTargetTexture>, IList<ITextureResourceHandle>);

		/// <remarks>
		/// TargetTextures: 'TextureCompositorTargetTexture[]' in Dingo, Dingo_1.0.32.5, 'TextureResourceHandle[]' in FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		TargetTexturesUnion TargetTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset: 'TextureCompositorAsset' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ITextureCompositorAsset? Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd7478348: 'QualityScalableUint' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: 0, Medium: 0, High: 0, Ultra: 0 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableUint _field_0xd7478348
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8172c2c5: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x8172c2c5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9c5ddedb: 'QualityScalableUint' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { Low: 0, Medium: 0, High: 0, Ultra: 0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IQualityScalableUint _field_0x9c5ddedb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc836df5c: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint _field_0xc836df5c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
