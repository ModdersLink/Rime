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
	/// TelemetrySdkAudioCommentarySamplesEvent, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ITelemetrySdkAudioCommentarySamplesEvent :
		ITelemetrySDKPinEvent
	{
		/// <remarks>
		/// mid: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// </remarks>
		string mid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// commLang: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// </remarks>
		string commLang
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// commentaryTeamIndex: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int commentaryTeamIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// variationId: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		uint variationId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
