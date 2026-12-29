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
	/// UIAreaMapCollectionAsset, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUIAreaMapCollectionAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DefaultMapVisualization: 'UIMapRegionVisualization' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IUIMapRegionVisualization? DefaultMapVisualization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Maps: 'UIAreaMapReference[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIAreaMapReference?> Maps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
