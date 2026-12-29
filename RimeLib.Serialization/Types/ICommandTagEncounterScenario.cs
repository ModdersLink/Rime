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
	/// CommandTagEncounterScenario, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ICommandTagEncounterScenario :
		IEncounterScenario
	{
		/// <remarks>
		/// CommandTag: 'AIDirectorCommandTag' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Name: "", Hash: 0 } in Beyond.<br/>
		/// </remarks>
		IAIDirectorCommandTag CommandTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommandName: 'CString' in Beyond.<br/>
		/// Flags: LayoutImmutable in Beyond.<br/>
		/// Default: "" in Beyond.<br/>
		/// </remarks>
		string CommandName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterType: 'CommandEncounterFilterType' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ICommandEncounterFilterType? FilterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SearchType: 'CommandEncounterSearchType' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ICommandEncounterSearchType? SearchType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
