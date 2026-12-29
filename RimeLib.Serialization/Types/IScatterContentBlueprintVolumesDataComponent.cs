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
	/// ScatterContentBlueprintVolumesDataComponent, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IScatterContentBlueprintVolumesDataComponent :
		ISubWorldDataComponent
	{
		/// <remarks>
		/// Volumes: 'BlueprintStreamingVolume[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<IBlueprintStreamingVolume> Volumes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
