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
	/// JuegoDatabaseData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoDatabaseData :
		IDataContainer
	{
		/// <remarks>
		/// TeamDatabaseData: 'JuegoTeamDatabaseData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IJuegoTeamDatabaseData> TeamDatabaseData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FoulOptions: 'FoulOptionsData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { OptionsData: null } in FC26.<br/>
		/// </remarks>
		IFoulOptionsData FoulOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RefOptions: 'RefOptions' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { RefereeStrictness: 0, OffsideRuleStrictness: 0 } in FC26.<br/>
		/// </remarks>
		IRefOptions RefOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
