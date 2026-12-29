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
	/// FBMorphRegionAssetNodeData, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface IFBMorphRegionAssetNodeData :
		IFBMorphNodeData
	{
		/// <remarks>
		/// RegionWeights: 'FBMorphVertexRegionWeightDataProvider' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFBMorphVertexRegionWeightDataProvider? RegionWeights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorSet: 'SourceColorSetDataAsset' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		ISourceColorSetDataAsset? ColorSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegionNames: 'CString[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<string> RegionNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
