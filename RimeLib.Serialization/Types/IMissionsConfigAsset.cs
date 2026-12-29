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
	/// MissionsConfigAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IMissionsConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// BlacklistMissions: 'Faction' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IFaction? BlacklistMissions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputName: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string OutputName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Factions: 'Faction[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IFaction?> Factions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadMissions: 'Faction' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IFaction? SquadMissions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
