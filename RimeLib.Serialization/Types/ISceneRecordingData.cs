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
	/// SceneRecordingData, declared in NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, Venice.<br/>
	/// </remarks>
	public interface ISceneRecordingData :
		IDataContainer
	{
		/// <remarks>
		/// Data: 'EntityRecordingData[]' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// </remarks>
		IList<IEntityRecordingData?> Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
