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
	/// AnimAssetToLevelResult, declared in Kingston, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston, Talladega.<br/>
	/// </remarks>
	public interface IAnimAssetToLevelResult :
		IAsset
	{
		/// <remarks>
		/// AssetToLevelMap: 'AnimLevelsContainingAsset[]' in Kingston, Talladega.<br/>
		/// Flags: none in Kingston, Talladega.<br/>
		/// </remarks>
		IList<IAnimLevelsContainingAsset> AssetToLevelMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
