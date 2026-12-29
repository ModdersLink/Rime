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
	/// SentenceInterruptMarkerBasedFeature, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISentenceInterruptMarkerBasedFeature :
		ISentencePlayerOptionalFeature
	{
		/// <remarks>
		/// LastExtendedImporterSettings: 'SentencePlayerMarkerBasedImporterConfiguration' in FC25, Madden25.<br/>
		/// Flags: none in FC25, Madden25.<br/>
		/// </remarks>
		ISentencePlayerMarkerBasedImporterConfiguration? LastExtendedImporterSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterruptMarkerBasedSettings: 'SentenceInterruptMarkerBasedSettings[]' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ISentenceInterruptMarkerBasedSettings> InterruptMarkerBasedSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterruptMarkerBasedEntries: 'SampleInterruptMarkerBasedEntry[]' in FC25, Madden25.<br/>
		/// Flags: none in FC25, Madden25.<br/>
		/// </remarks>
		IList<ISampleInterruptMarkerBasedEntry> InterruptMarkerBasedEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtendedImporterSettings: 'SentencePlayerMarkerBasedImporterConfiguration' in FC25, Madden25.<br/>
		/// Flags: none in FC25, Madden25.<br/>
		/// </remarks>
		ISentencePlayerMarkerBasedImporterConfiguration? ExtendedImporterSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceInterruptOffsetTime: 'Float32' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float ForceInterruptOffsetTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterruptFadeTime: 'Float32' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: 0.4 in FC26.<br/>
		/// </remarks>
		float InterruptFadeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SilenceRegionInterruptFadeTime: 'Float32' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: 0.1 in FC26.<br/>
		/// </remarks>
		float SilenceRegionInterruptFadeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
