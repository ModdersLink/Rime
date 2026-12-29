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
	/// BFCheckpointLevelDescriptionComponent, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IBFCheckpointLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// Checkpoints: 'BFCheckpointRuntimeDesc[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<IBFCheckpointRuntimeDesc> Checkpoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
