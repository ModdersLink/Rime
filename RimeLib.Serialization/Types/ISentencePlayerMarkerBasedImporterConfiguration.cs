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
	/// SentencePlayerMarkerBasedImporterConfiguration, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Madden25, Blittable | ValueType in FC26, Madden26.<br/>
	/// </remarks>
	public interface ISentencePlayerMarkerBasedImporterConfiguration :
		IDataContainer
	{
		/// <remarks>
		/// SilenceDetectionNoiseFloor: 'Float64' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: -35.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		double SilenceDetectionNoiseFloor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalizationLevel: 'Float64' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		double NormalizationLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrailingPadLengthInMs: 'UInt32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 3 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		uint TrailingPadLengthInMs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeadingPadLengthInMs: 'UInt32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 3 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		uint LeadingPadLengthInMs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumRegionLengthInMs: 'UInt32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 10 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		uint MinimumRegionLengthInMs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindowSizeInMs: 'UInt32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 10 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		uint WindowSizeInMs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChosenNormalizationMethod: 'SentencePlayerNormalizationMethod' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		SentencePlayerNormalizationMethod ChosenNormalizationMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumSilenceLengthInMs: 'UInt32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 100 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		uint MinimumSilenceLengthInMs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
