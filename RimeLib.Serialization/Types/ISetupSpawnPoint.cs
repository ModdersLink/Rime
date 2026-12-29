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
	/// SetupSpawnPoint, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISetupSpawnPoint :
		IOperation
	{
		/// <remarks>
		/// PlayerSpawner: 'Blueprint' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlueprint? PlayerSpawner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Buggy: 'Blueprint' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlueprint? Buggy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
