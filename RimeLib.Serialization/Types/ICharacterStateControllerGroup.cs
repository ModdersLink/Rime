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
	/// CharacterStateControllerGroup, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateControllerGroup
	{
		/// <remarks>
		/// Name: 'CString' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: "" in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllersInGroup: 'CharacterStateBaseControllerData[]' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<ICharacterStateBaseControllerData?> ControllersInGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
