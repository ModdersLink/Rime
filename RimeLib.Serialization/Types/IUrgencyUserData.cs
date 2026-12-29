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
	/// UrgencyUserData, declared in Havana, MOHW, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, MOHW, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUrgencyUserData :
		IDataContainer
	{
		/// <summary>
		/// The type of UrgencyUserData.Base, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IUrgencyUserData?: 'UrgencyUserData' from Venice.<br/>
		/// </remarks>
		public union BaseUnion(IDataContainer?, IUrgencyUserData?);

		/// <summary>
		/// The type of UrgencyUserData.ModifierSets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;IUrgencySetData?&gt;: 'UrgencySetData[]' from Venice.<br/>
		/// </remarks>
		public union ModifierSetsUnion(IList<IDataContainer?>, IList<IUrgencySetData?>);

		/// <remarks>
		/// Base: 'DataContainer' in MOHW, 'UrgencyUserData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		BaseUnion Base
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UrgencyModifiers: 'UrgencyModifierData[]' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		IList<IUrgencyModifierData> UrgencyModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifierSets: 'DataContainer[]' in MOHW, 'UrgencySetData[]' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		ModifierSetsUnion ModifierSets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
