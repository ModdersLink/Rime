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
	/// PlaylistCollectionEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IPlaylistCollectionEntityData :
		IEntityData,
		IPlaylistCollectionBaseEntityData
	{
		/// <remarks>
		/// EventMetaData: 'EventMetaDataCollection' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IEventMetaDataCollection? EventMetaData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
