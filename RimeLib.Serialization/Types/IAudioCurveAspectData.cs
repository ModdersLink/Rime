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
	/// AudioCurveAspectData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IAudioCurveAspectData :
		IFC_ConversationAspectData
	{
		/// <remarks>
		/// CurveDefinitions: 'AudioCurveTypesDefinitions' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IAudioCurveTypesDefinitions? CurveDefinitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AudioCurves: 'AudioCurveDataMapping[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<IAudioCurveDataMapping?> AudioCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
