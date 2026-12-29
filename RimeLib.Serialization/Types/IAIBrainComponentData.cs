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
	/// AIBrainComponentData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IAIBrainComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// OverrideSpecialization: 'AISpecialization' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IAISpecialization? OverrideSpecialization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
