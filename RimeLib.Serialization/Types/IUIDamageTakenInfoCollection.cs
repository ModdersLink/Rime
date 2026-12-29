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
	/// UIDamageTakenInfoCollection, declared in Casablanca, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IUIDamageTakenInfoCollection :
		IDataContainer
	{
		/// <remarks>
		/// DamageTaken: 'UIDamageTakenInfo[]' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<IUIDamageTakenInfo?> DamageTaken
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
