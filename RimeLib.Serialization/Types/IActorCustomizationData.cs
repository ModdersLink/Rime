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
	/// ActorCustomizationData, declared in Casablanca, Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IActorCustomizationData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// VisualGroups: 'CustomizeVisual[]' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<ICustomizeVisual> VisualGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntGameStates: 'WriteAntGameStateData[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<IWriteAntGameStateData?> AntGameStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
