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
	/// ActorCustomizationComponentData, declared in Casablanca, Incom, Pamplona, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Pamplona, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IActorCustomizationComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Customization: 'ActorCustomizationData' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IActorCustomizationData? Customization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameviewVisualGroups: 'CustomizeVisual[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<ICustomizeVisual> GameviewVisualGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
