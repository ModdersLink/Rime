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
	/// AppearanceComponentSpawnData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IAppearanceComponentSpawnData :
		IExtraSpawnData
	{
		/// <remarks>
		/// AppearanceCustomizations: 'AppearanceCustomizations' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { MorphHead: null, MorphHeadNoEars: null, Tint: null } in DAI.<br/>
		/// </remarks>
		IAppearanceCustomizations AppearanceCustomizations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshSets: 'AppearanceMeshSet[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IAppearanceMeshSet?> MeshSets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen3ClothSets: 'ClothAssetInstance[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IClothAssetInstance?> Gen3ClothSets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
