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
	/// MorphTargetsBlueprint, declared in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface IMorphTargetsBlueprint :
		IBlueprint
	{
		/// <remarks>
		/// Mesh: 'MeshAsset' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IMeshAsset? Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModelAssetType: 'ModelAssetType' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: 4 in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 5 in DAI.<br/>
		/// </remarks>
		ModelAssetType ModelAssetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariationLinks: 'VariationLink[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IVariationLink> VariationLinks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
