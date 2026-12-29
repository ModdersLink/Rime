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
	/// SeverityChanceTable, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISeverityChanceTable
	{
		/// <summary>
		/// The type of SeverityChanceTable.severityWearMinor, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Madden25.<br/>
		/// float: 'Float32' from Madden26.<br/>
		/// </remarks>
		public union severityWearMinorUnion(int, float);

		/// <summary>
		/// The type of SeverityChanceTable.severityWearModerate, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Madden25.<br/>
		/// float: 'Float32' from Madden26.<br/>
		/// </remarks>
		public union severityWearModerateUnion(int, float);

		/// <summary>
		/// The type of SeverityChanceTable.severityWearSevere, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Madden25.<br/>
		/// float: 'Float32' from Madden26.<br/>
		/// </remarks>
		public union severityWearSevereUnion(int, float);

		/// <summary>
		/// The type of SeverityChanceTable.severityCouplePlays, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Madden25.<br/>
		/// float: 'Float32' from Madden26.<br/>
		/// </remarks>
		public union severityCouplePlaysUnion(int, float);

		/// <summary>
		/// The type of SeverityChanceTable.severityCoupleQtrs, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Madden25.<br/>
		/// float: 'Float32' from Madden26.<br/>
		/// </remarks>
		public union severityCoupleQtrsUnion(int, float);

		/// <summary>
		/// The type of SeverityChanceTable.severityGameEnding, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Madden25.<br/>
		/// float: 'Float32' from Madden26.<br/>
		/// </remarks>
		public union severityGameEndingUnion(int, float);

		/// <summary>
		/// The type of SeverityChanceTable.severityCoupleGames, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Madden25.<br/>
		/// float: 'Float32' from Madden26.<br/>
		/// </remarks>
		public union severityCoupleGamesUnion(int, float);

		/// <summary>
		/// The type of SeverityChanceTable.severitySeveralGames, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Madden25.<br/>
		/// float: 'Float32' from Madden26.<br/>
		/// </remarks>
		public union severitySeveralGamesUnion(int, float);

		/// <summary>
		/// The type of SeverityChanceTable.severitySeasonEnding, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Madden25.<br/>
		/// float: 'Float32' from Madden26.<br/>
		/// </remarks>
		public union severitySeasonEndingUnion(int, float);

		/// <summary>
		/// The type of SeverityChanceTable.severityCareerending, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Madden25.<br/>
		/// float: 'Float32' from Madden26.<br/>
		/// </remarks>
		public union severityCareerendingUnion(int, float);

		/// <remarks>
		/// severityWearMinor: 'Int32' in Madden25, 'Float32' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		severityWearMinorUnion severityWearMinor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// severityWearModerate: 'Int32' in Madden25, 'Float32' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		severityWearModerateUnion severityWearModerate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// severityWearSevere: 'Int32' in Madden25, 'Float32' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		severityWearSevereUnion severityWearSevere
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// severityCouplePlays: 'Int32' in Madden25, 'Float32' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		severityCouplePlaysUnion severityCouplePlays
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// severityCoupleQtrs: 'Int32' in Madden25, 'Float32' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		severityCoupleQtrsUnion severityCoupleQtrs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// severityGameEnding: 'Int32' in Madden25, 'Float32' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		severityGameEndingUnion severityGameEnding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// severityCoupleGames: 'Int32' in Madden25, 'Float32' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		severityCoupleGamesUnion severityCoupleGames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// severitySeveralGames: 'Int32' in Madden25, 'Float32' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		severitySeveralGamesUnion severitySeveralGames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// severitySeasonEnding: 'Int32' in Madden25, 'Float32' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		severitySeasonEndingUnion severitySeasonEnding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// severityCareerending: 'Int32' in Madden25, 'Float32' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		severityCareerendingUnion severityCareerending
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
