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
	/// DebrisClusterPartSoundCollectionComponentData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDebrisClusterPartSoundCollectionComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// DebrisClusterPartSounds: 'DebrisClusterPartSound[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDebrisClusterPartSound> DebrisClusterPartSounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
