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
	/// FC_WarnAboutLoadTimesAspectData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IFC_WarnAboutLoadTimesAspectData :
		IFC_ConversationAspectData
	{
		/// <remarks>
		/// LevelLoadIgnoreTime: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 45.0 in Beyond, Morrison.<br/>
		/// </remarks>
		float LevelLoadIgnoreTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Warn: 'QualityScalableBool' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, Morrison.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Beyond, Morrison.<br/>
		/// </remarks>
		IQualityScalableBool Warn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
