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
	/// ImporterSettingEntry, declared in FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26, Madden26.<br/>
	/// </remarks>
	public interface IImporterSettingEntry
	{
		/// <remarks>
		/// Setting: 'SentencePlayerMarkerBasedImporterConfiguration' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: { SilenceDetectionNoiseFloor: -35.0, NormalizationLevel: 0.0, TrailingPadLengthInMs: 3, LeadingPadLengthInMs: 3, MinimumRegionLengthInMs: 10, WindowSizeInMs: 10, ChosenNormalizationMethod: 0, MinimumSilenceLengthInMs: 100 } in FC26, Madden26.<br/>
		/// </remarks>
		ISentencePlayerMarkerBasedImporterConfiguration? Setting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Announcer: 'CString' in FC26, Madden26.<br/>
		/// Flags: none in FC26, Madden26.<br/>
		/// Default: "" in FC26, Madden26.<br/>
		/// </remarks>
		string Announcer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
