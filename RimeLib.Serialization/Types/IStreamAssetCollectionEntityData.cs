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
	/// StreamAssetCollectionEntityData, declared in Genesis, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, NFS12.<br/>
	/// </remarks>
	public interface IStreamAssetCollectionEntityData :
		IGameComponentEntityData,
		IGameEntityData
	{
		/// <remarks>
		/// Assets: 'Asset[]' in Genesis, NFS12.<br/>
		/// Flags: none in Genesis, NFS12.<br/>
		/// </remarks>
		IList<IAsset?> Assets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
