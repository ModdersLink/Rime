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
	/// AvailableGameData, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IAvailableGameData
	{
		/// <summary>
		/// The type of AvailableGameData.availableMutators, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IAvailableMutator?&gt;: 'AvailableMutator[]' from Casablanca.<br/>
		/// IList&lt;IMutator?&gt;: 'Mutator[]' from Kingston.<br/>
		/// </remarks>
		public union availableMutatorsUnion(IList<IAvailableMutator?>, IList<IMutator?>);

		/// <remarks>
		/// availableMutators: 'AvailableMutator[]' in Casablanca, 'Mutator[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		availableMutatorsUnion availableMutators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// availableMaps: 'AvailableMapEntry[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<IAvailableMapEntry> availableMaps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
