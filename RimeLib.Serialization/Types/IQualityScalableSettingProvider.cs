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
	/// QualityScalableSettingProvider, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IQualityScalableSettingProvider :
		ISettingProvider
	{
		/// <remarks>
		/// Value: 'QualityScalableFloat' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IQualityScalableFloat Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
