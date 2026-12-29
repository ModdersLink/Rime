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
	/// CraniumMaterialDecalLibrary, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumMaterialDecalLibrary :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// MaterialName: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string MaterialName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Categories: 'CraniumDecalCategory[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumDecalCategory?> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdsToEncodings: 'AtgSurfaceTypeIdEncodingPair[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IAtgSurfaceTypeIdEncodingPair> IdsToEncodings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceTypes: 'AtgSurfaceTypePreset[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IAtgSurfaceTypePreset?> SurfaceTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlaskaCompositorConfig: 'TextureCompositorAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ITextureCompositorAsset? AlaskaCompositorConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalLibraryId: 'CraniumDecalLibraryId' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICraniumDecalLibraryId? DecalLibraryId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
