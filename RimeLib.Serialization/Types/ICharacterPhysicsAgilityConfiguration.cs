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
	/// CharacterPhysicsAgilityConfiguration, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ICharacterPhysicsAgilityConfiguration :
		IDataContainer
	{
		/// <remarks>
		/// States: 'CharacterStateData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<ICharacterStateData?> States
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseData: 'CharacterPoseData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<ICharacterPoseData?> PoseData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
